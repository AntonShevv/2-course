function extend(...objects) {
    return Object.assign({}, ...objects);
}
   

const obj1 = { a: 1, b: 2 };
const obj2 = { c: 3 };

const obj3 = { a: 1, b: 2};
const obj4 = { c: 3 };
const obj5 = { d: 4 };

const obj6 = { a: 1, b: 2 };
const obj7 = { a: 3, c: 3 };

const newObject = extend(obj1,obj2);
const newObject2 = extend(obj3,obj4,obj5);
const newObject3 = extend(obj6,obj7);

console.log(newObject);
console.log(newObject2);
console.log(newObject3);