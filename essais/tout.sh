timeout 90 bash essais/c.sh Aurelle.exe src/*.cs </dev/null 2>&1 | iconv -f cp850 -t utf-8 | sed 's/.*\\src/src/' | grep -v '^$' | head -20
for t in "$@"; do n=$(echo $t | tr ' /' '__'); timeout 100 ./Aurelle.exe --test $t </dev/null > essais/t_$n.txt 2>&1 & done; wait
for t in "$@"; do n=$(echo $t | tr ' /' '__'); echo "== $t"; tail -n ${N:-7} essais/t_$n.txt | iconv -f cp850 -t utf-8 -c | cut -c1-420; done
