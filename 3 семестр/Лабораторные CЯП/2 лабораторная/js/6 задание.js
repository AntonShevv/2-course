function uniqueString(arr1, arr2) {
    let arr3 = [];

    for (let i = 0; i < arr1.length; i++) {
        let str = arr1[i];

        if (!arr2.includes(str)) {
            arr3.push(str); 
        }
    }

    return arr3;
}

let arr1 = ["apple", "banana","green" ,"red"];
let arr2 = ["orange", "apple","green"];

let arr3 = uniqueString(arr1, arr2);
alert(arr3.join(', ')); 
