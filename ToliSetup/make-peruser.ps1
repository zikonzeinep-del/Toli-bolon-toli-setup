# Build-ийн дараа MSI-г админ эрхгүйгээр суудаг болгоно.
# Summary Information-ийн Word Count = 2 (шахсан) + 8 (UAC elevation шаардахгүй) = 10.
param([Parameter(Mandatory = $true)][string]$MsiPath)

$installer = New-Object -ComObject WindowsInstaller.Installer
$db = $installer.OpenDatabase($MsiPath, 1)   # 1 = transact (бичих)

# Per-user суулгалт: ALLUSERS-ийг хоосон, MSIINSTALLPERUSER-ийг 1 болгоно.
foreach ($sql in @(
    "DELETE FROM Property WHERE Property='ALLUSERS'",
    "DELETE FROM Property WHERE Property='MSIINSTALLPERUSER'",
    "INSERT INTO Property (Property, Value) VALUES ('MSIINSTALLPERUSER', '1')"
)) {
    $view = $db.OpenView($sql)
    $view.Execute()
    $view.Close()
}

$summary = $db.GetType().InvokeMember("SummaryInformation", "GetProperty", $null, $db, @(1))
$summary.GetType().InvokeMember("Property", "SetProperty", $null, $summary, @(15, 10))
$summary.Persist()
$db.Commit()
[void][System.Runtime.InteropServices.Marshal]::ReleaseComObject($summary)
[void][System.Runtime.InteropServices.Marshal]::ReleaseComObject($db)

Write-Host "make-peruser: $MsiPath -> per-user, no elevation"
