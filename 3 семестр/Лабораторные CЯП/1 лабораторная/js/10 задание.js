function returnString( str3,str1 = "ant", str2 = "default",) {
    return `${str1} ${str2} ${str3}`;
}

let str3 = prompt("Введите текст для третьего параметра", '');

let result = returnString(str3);

alert(result);
