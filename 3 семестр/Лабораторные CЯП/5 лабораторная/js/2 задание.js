function getVolume(a) {
    return (b) => {
        return (c) => {
            return a * b * c
        }
    }
}

console.log(getVolume(1)(2)(3)); // 6

const fixed = getVolume(100);

console.log(fixed(1)(2)); // 200
console.log(fixed(5)(2)); // 1000