$ErrorActionPreference='Stop'
$assemblyPath = Join-Path $PSScriptRoot '../QCU_SDOTS/bin/Debug/QCU_SDOTS.exe'
$assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $assemblyPath).Path)
$open=$assembly.GetType('QCU_SDOTS.SqliteDatabase').GetMethod('OpenConnectionIn',[Reflection.BindingFlags]'NonPublic, Static')
$folder=[IO.Path]::Combine([IO.Path]::GetTempPath(), 'qcu-phase1-' + [guid]::NewGuid())
$c = $open.Invoke($null,@($folder))
try {
 $q=$c.CreateCommand()
 $q.CommandText='PRAGMA foreign_keys'
 if ($q.ExecuteScalar() -ne 1) {throw 'foreign keys disabled'}
 $q.CommandText="UPDATE departments SET is_active=0 WHERE department_id=1"
 if ($q.ExecuteNonQuery() -ne 1) {throw 'fixture missing'}
} finally {$c.Dispose()}
$c=$open.Invoke($null,@($folder))
try {
 $q=$c.CreateCommand()
 $q.CommandText='SELECT is_active FROM departments WHERE department_id=1'
 if ($q.ExecuteScalar() -ne 0) {throw 'seed overwrote edit'}
 $q.CommandText='PRAGMA foreign_keys'
 if ($q.ExecuteScalar() -ne 1) {throw 'foreign keys disabled on reopen'}
} finally {$c.Dispose()}
'Provider first open, FK enforcement on both connections, and reopen preserving edit passed.'
$testFile = Join-Path $folder 'qcu_sdots.sqlite3'
[IO.File]::Delete($testFile)
[IO.Directory]::Delete($folder)
