const nums = [1, [1, 2, [3, 4]], [2, 4]];

const result = nums.reduce((acc, value) => {
   return acc.concat(Array.isArray(value) ? value.flat(Infinity) : value);
}, []);

const sum = result.reduce((acc, value) => acc + value, 0);
console.log(result);
console.log(sum);
