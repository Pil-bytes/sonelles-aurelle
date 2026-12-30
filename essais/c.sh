o=$(cygpath -w "$1"); shift; f=(); for x in "$@"; do f+=("$(cygpath -w "$x")"); done
"/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe" -nologo -codepage:65001 -optimize+ -platform:x64 -nowarn:0649,0169,0414 "-out:$o" -r:System.Windows.Forms.dll -r:System.Drawing.dll -r:System.IO.Compression.dll -r:System.IO.Compression.FileSystem.dll "${f[@]}"
