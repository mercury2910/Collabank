if exist "%1.locked" del "%1.locked"
if exist "%1" if not exist "%1.locked" move "%1" "%1.locked"
