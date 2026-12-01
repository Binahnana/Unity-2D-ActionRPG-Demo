$ErrorActionPreference = 'Continue'
$mg = 'D:\unity\engine\6000.3.21f1\Editor\Data\Managed'
$sa = 'D:\unity\Project\Demo\Library\ScriptAssemblies'
$saReal = (Get-ChildItem 'D:\unity' -Directory | Where-Object { Test-Path (Join-Path $_.FullName 'Demo\Library\ScriptAssemblies') } | Select-Object -First 1).FullName
if ($saReal) { $sa = Join-Path $saReal 'Demo\Library\ScriptAssemblies' }

$paths = @("$mg\UnityEngine\UnityEngine.CoreModule.dll",
           "$mg\UnityEngine\UnityEngine.Physics2DModule.dll",
           "$mg\UnityEngine\UnityEngine.TilemapModule.dll",
           "$mg\UnityEditor.CoreModule.dll",
           "$sa\Unity.RenderPipelines.Core.Runtime.dll",
           "$sa\Unity.RenderPipelines.Universal.Runtime.dll",
           "$sa\Unity.2D.Sprite.Editor.dll")
$asm = @()
foreach ($p in $paths) { if (Test-Path $p) { $asm += [System.Reflection.Assembly]::LoadFile($p) } else { "MISSING: $p" } }

function Show($typeName) {
  $t = $null
  foreach ($a in $asm) { $t = $a.GetType($typeName); if ($t) { break } }
  if (-not $t) { "=== $typeName NOT FOUND"; return }
  "=== $typeName"
  "  PROPS: " + (($t.GetProperties('Public,Instance,Static') | ForEach-Object { $_.Name + ':' + $_.PropertyType.Name }) -join ', ')
  "  FIELDS: " + (($t.GetFields('Public,Instance,Static') | ForEach-Object { $_.Name + ':' + $_.FieldType.Name }) -join ', ')
}

Show 'UnityEditor.U2D.Sprites.SpriteRect'
Show 'UnityEngine.Rendering.Universal.UniversalAdditionalCameraData'
Show 'UnityEngine.Tilemaps.TilemapCollider2D'
Show 'UnityEngine.CompositeCollider2D'

"=== Renderer2D types"
foreach ($a in $asm) { $a.GetTypes() | Where-Object { $_.Name -like 'Renderer2D*' } | ForEach-Object { "  " + $_.FullName + " base=" + $_.BaseType.Name } }

"=== EEditCapability values"
foreach ($a in $asm) { $t = $a.GetType('UnityEditor.U2D.Sprites.EEditCapability'); if ($t) { [Enum]::GetNames($t) -join ', ' } }
