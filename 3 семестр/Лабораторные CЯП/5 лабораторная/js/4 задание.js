var str = "John";
var num = 12345;

function GetSum(a = 5, b = 2) {
    return a + b;
}

console.log(window.str); 
console.log(window.num);  
console.log(window.GetSum());

window.str = "Doe";
window.num = 54321;

console.log(str); 
console.log(window.num);    
