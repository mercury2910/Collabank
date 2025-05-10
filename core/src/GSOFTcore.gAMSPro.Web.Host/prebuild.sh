file="$1"
if [ -e "${file}.locked" ]; then 
    rm "${file}.locked"
fi
if [ -e "$file" ] && [ ! -e "${file}.locked" ]; then 
    mv "$file" "${file}.locked"
fi