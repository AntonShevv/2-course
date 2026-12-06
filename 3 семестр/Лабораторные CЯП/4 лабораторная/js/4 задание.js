const Cach = new WeakMap();

function process(input) {
    if (Cach.has(input)) {
        console.log("Данные с WeakMap");
        return Cach.get(input);
    }
    
    console.log("Результаты расчета");

    let result = input.value * 10; 
    Cach.set(input, result);
    
    return result;
}

let input1 = { value: 7 };
let input2 = { value: 2 };

console.log(process(input1)); 
console.log(process(input2));
console.log(process(input1)); 
console.log(process(input2)); 
