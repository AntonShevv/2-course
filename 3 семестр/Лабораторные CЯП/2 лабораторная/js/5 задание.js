function multiplyString(n, s) {
    let result = '';

    for (let i = 0; i < n; i++) {
        result += s;
        result += " ";
    }

    return result;
}

let n = 5;
let s = "anton";

let result = multiplyString(n, s);
console.log(result); 