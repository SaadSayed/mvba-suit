for f in *actual*; do mv -v "$f" "${f/actual/expected}"; done;
for f in *expected.csv; do 7z a -sdel "$f".7z "$f"; done;
