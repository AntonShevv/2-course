function reverseString(str) {
    let reversedStr = str.split('').reverse().join('');
    let result = reversedStr.replace(/[^a-zA-Z]/g, '');

    return result;
}

let str = "JavaScript 153выйцй 12";
let reversedStr = reverseString(str);
alert(reversedStr);
