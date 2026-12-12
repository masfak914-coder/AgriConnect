# Run after starting all five apps. Creates distinct demo records in the configured databases.
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$config=Get-Content .\AgriConnect.Mvc\appsettings.json -Raw | ConvertFrom-Json
function Call($service,$path,$method,$role,$email,$body=$null) {
 $h=@{'X-Internal-Key'=$config.InternalApiKey;'X-Actor'=$email;'X-Role'=$role}
 $args=@{Uri=($config.Services.$service+'/'+$path);Method=$method;Headers=$h;ContentType='application/json'}
 if($null -ne $body){$args.Body=($body|ConvertTo-Json -Depth 5)}
 Invoke-RestMethod @args
}
foreach($port in 5101,5102,5103,5104){Invoke-RestMethod "http://localhost:$port/health"|Out-Null}
$f='farmer@agriconnect.local';$s='supplier@agriconnect.local';$o='officer@agriconnect.local';$a='admin@agriconnect.local'
$login=Call Admin login Post Guest anonymous @{email=$f;password='Demo@1234'}
if($login.role -ne 'Farmer'){throw 'Login failed'}
$item='Test fertilizer '+([Guid]::NewGuid().ToString('N').Substring(0,8));$date=(Get-Date).AddDays(7).ToString('yyyy-MM-dd')
$req=Call Farmer requests Post Farmer $f @{item=$item;quantity=10;location='Test farm';region='Ampara';preferredDate=$date}
if($req.assignedOfficer -ne $o){throw 'Officer assignment failed'}
$visible=Call Farmer requests Get Supplier $s
if(-not ($visible|Where-Object id -eq $req.id)){throw 'Regional inbox failed'}
Call Supplier inventory Post Supplier $s @{item=$item;stock=50;price=250}|Out-Null
$q=Call Supplier quotes Post Supplier $s @{requestId=$req.id;stock=50;unitPrice=250;deliveryDate=$date}
Call Officer "decisions/$($req.id)" Post Officer $o @{approved=$true;notes='Smoke test: suitable'}|Out-Null
$order=Call Farmer "requests/$($req.id)/confirm" Post Farmer $f @{quoteId=$q.id}
if($order.status -ne 'Confirmed' -or $order.total -ne 2500){throw 'Order confirmation failed'}
function Expect-Rejected([scriptblock]$action, [int]$status, [string]$label) {
    try { & $action | Out-Null }
    catch {
        if ($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq $status) { return }
        throw
    }
    throw "$label should have returned HTTP $status"
}
Expect-Rejected { Call Farmer "requests/$($req.id)/delivery" Post Supplier $s @{status='Dispatched'} } 400 'Dispatch without payment'
$payment=Call Farmer payments Post Farmer $f @{requestId=$req.id;paymentMethod='OnlineDemo';amount=1}
if($payment.paymentStatus -ne 'Paid' -or $payment.amount -ne 2500 -or -not $payment.isDemo -or -not $payment.paymentDate){throw 'Online demo payment failed'}
$repeat=Call Farmer payments Post Farmer $f @{requestId=$req.id;paymentMethod='OnlineDemo'}
if($repeat.id -ne $payment.id -or $repeat.transactionId -ne $payment.transactionId){throw 'Duplicate payment created'}
Expect-Rejected { Call Farmer payments Post Farmer $f @{requestId=$req.id;paymentMethod='COD'} } 400 'Change existing method'
Expect-Rejected { Call Farmer "payments/$($payment.id)/confirm" Post Supplier $s @{} } 400 'Online payment supplier confirmation'
Expect-Rejected { Call Farmer payments Get Officer $o } 403 'Officer payment access'
$read=Call Farmer "payments/$($payment.id)" Get Admin $a
if($read.transactionId -ne $payment.transactionId){throw 'Admin payment read failed'}
Call Farmer "requests/$($req.id)/delivery" Post Supplier $s @{status='Dispatched'}|Out-Null
$done=Call Farmer "requests/$($req.id)/delivery" Post Supplier $s @{status='Delivered'}
if($done.deliveryStatus -ne 'Delivered'){throw 'Delivery failed'}
$inventory=Call Supplier inventory Get Supplier $s
if(($inventory|Where-Object item -eq $item).stock -ne 40){throw 'Stock reservation failed'}
Call Admin accounts Get Admin $a|Out-Null
Write-Host "PASS: login, request, inventory, quotation, approval, confirmation, stock reservation, delivery and admin read (request #$($req.id))." -ForegroundColor Green

$crop=Call Farmer crops Post Farmer $f @{name='Test rice';quantity=20;price=150;contact='demo-contact'}
$public=Call Farmer crops Get Guest anonymous
if(-not ($public|Where-Object id -eq $crop.id)){throw 'Public marketplace failed'}
if(($public|Where-Object id -eq $crop.id).farmer){throw 'Guest owner email leaked'}
Call Farmer "crops/$($crop.id)" Delete Farmer $f|Out-Null
$other=Call Farmer requests Post Farmer $f @{item=$item;quantity=1;location='Test Colombo';region='Colombo';preferredDate=$date}
if((Call Farmer requests Get Supplier $s)|Where-Object id -eq $other.id){throw 'Cross-district request leaked'}
Write-Host 'PASS: regional routing, officer assignment, public crop access and guest privacy.' -ForegroundColor Green

# Second order: cash on delivery. The same supplier still has 40 units after the first order.
$cod=Call Farmer requests Post Farmer $f @{item=$item;quantity=5;location='COD demo farm';region='Ampara';preferredDate=$date}
Expect-Rejected { Call Farmer payments Post Farmer $f @{requestId=$cod.id;paymentMethod='COD'} } 400 'Payment before confirmation'
$cq=Call Supplier quotes Post Supplier $s @{requestId=$cod.id;stock=40;unitPrice=250;deliveryDate=$date}
Call Officer "decisions/$($cod.id)" Post Officer $o @{approved=$true;notes='COD test approved'}|Out-Null
Call Farmer "requests/$($cod.id)/confirm" Post Farmer $f @{quoteId=$cq.id}|Out-Null
$cash=Call Farmer payments Post Farmer $f @{requestId=$cod.id;paymentMethod='COD'}
if($cash.paymentStatus -ne 'Pending' -or $cash.amount -ne 1250 -or $cash.paymentDate){throw 'COD selection failed'}
Expect-Rejected { Call Farmer "payments/$($cash.id)/confirm" Post Supplier $s @{} } 400 'Early COD confirmation'
Expect-Rejected { Call Farmer "payments/$($cash.id)/confirm" Post Farmer $f @{} } 403 'Farmer COD confirmation'
# A different active farmer and supplier must not see or modify this payment.
$otherFarmer='payment-farmer-'+([Guid]::NewGuid().ToString('N'))+'@example.test'
$otherSupplier='payment-supplier-'+([Guid]::NewGuid().ToString('N'))+'@example.test'
Call Admin register Post Guest anonymous @{name='Other demo farmer';email=$otherFarmer;password='Demo@1234';role='Farmer';region='Ampara'}|Out-Null
Call Admin register Post Guest anonymous @{name='Other demo supplier';email=$otherSupplier;password='Demo@1234';role='Supplier';region='Ampara'}|Out-Null
Expect-Rejected { Call Farmer "payments/$($cash.id)" Get Farmer $otherFarmer } 404 'Other farmer receipt'
Expect-Rejected { Call Farmer "payments/$($cash.id)" Get Supplier $otherSupplier } 404 'Other supplier receipt'
Expect-Rejected { Call Farmer payments Post Farmer $otherFarmer @{requestId=$cod.id;paymentMethod='COD'} } 403 'Other farmer payment'
Call Farmer "requests/$($cod.id)/delivery" Post Supplier $s @{status='Dispatched'}|Out-Null
Call Farmer "requests/$($cod.id)/delivery" Post Supplier $s @{status='Delivered'}|Out-Null
Expect-Rejected { Call Farmer "payments/$($cash.id)/confirm" Post Supplier $otherSupplier @{} } 403 'Other supplier COD confirmation'
$paid=Call Farmer "payments/$($cash.id)/confirm" Post Supplier $s @{}
if($paid.paymentStatus -ne 'Paid' -or -not $paid.paymentDate){throw 'COD collection failed'}
$again=Call Farmer "payments/$($cash.id)/confirm" Post Supplier $s @{}
if($again.paymentDate -ne $paid.paymentDate){throw 'COD retry changed collection time'}
$records=Call Farmer payments Get Farmer $f
$history=@($records | Where-Object requestId -eq $cod.id)
if($history.Count -ne 1 -or $history[0].paymentStatus -ne 'Paid'){throw 'Payment history or uniqueness failed'}
$inventory=Call Supplier inventory Get Supplier $s
if(($inventory|Where-Object item -eq $item).stock -ne 35){throw 'Payment workflow changed inventory incorrectly'}
Write-Host 'PASS: online demo, COD, payment amount, unique record, ownership, role checks, delivery gating, and history.' -ForegroundColor Green
