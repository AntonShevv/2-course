function params(a, b) {
    if (a === b) {
        return 4 * a; 
    } else {
        return a * b; 
    }
}

let param = function (a, b) {
    if (a === b) {
        return 4 * a; 
    } else {
        return a * b; 
    }
};

let params_2 = (a, b) => {
    return a === b ? 4 * a : a * b;
};

let a = 5;
let b = 4;

alert("Function Declaration = " + params(a, b));
alert("Function Expression = " + param(a, b));
alert("Arrow function = " + params_2(a, b));

// null undefined confirm стрелочная функция