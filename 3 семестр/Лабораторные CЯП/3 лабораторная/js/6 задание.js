function buildPyramid(numOfFloors) {
    let pyramid = [];
    
    for (let i = 1; i <= numOfFloors; i++) {
        const spaces = ' '.repeat(numOfFloors - i);
        const stars = '*'.repeat(2 * i - 1);
        
        pyramid.push(spaces + stars + spaces);
    }
    
    return pyramid;
}

console.log(buildPyramid(3));