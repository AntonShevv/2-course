//1
let myPromise = new Promise((resolve, reject) => {
    setTimeout(() => {
        const randNumber = Math.random();
        resolve(randNumber);
    }, 3000)
})
myPromise.then((resolve) => console.log(resolve));


// 2
function getRandNumber(delay) {
    return new Promise((resolve, reject) => {
        setTimeout(() => {
            const randNumber = Math.random();
            resolve(randNumber);
        }, delay)
    });
}

let promise1 = getRandNumber(3000);
let promise2 = getRandNumber(3000);
let promise3 = getRandNumber(3000);

Promise.all([promise1, promise2, promise3])
    .then((results) => {
        console.log("Результат 3 промисов", results);
    })
    .catch((error) => {
        console.log("Ошибка", error);
    });



//3
let prom = new Promise((res, rej) => {
    rej('ku')
})

prom
    .then(() => console.log(1))
    .catch(() => console.log(2))
    .catch(() => console.log(3))
    .then(() => console.log(4))
    .then(() => console.log(5))
   


// 4
let prom2 = new Promise((resolve, reject) => {
    resolve(21);
})

prom2
    .then((resolve) => {
        console.log(resolve);
        return resolve;
    })
    .then((resolve) => {
        console.log(resolve * 2);
    })



// 5
async function promis() {
    let promise = new Promise((resolve, reject) => {
        resolve(21);
    })

    let curr = await promise;
    console.log(curr);
    let curr2 = await curr * 2;
    console.log(curr2)
}

promis();



//7 
/*
let promise1e = new Promise((res,rej) => {
    res('Resolved promise - 1');
})

promise1e
.then((res) => {
    console.log('Resolved promise - 2');
    return "OK";
})
.then((res) => {
    console.log(res);
})*/


/*
// 8

let promise7 = new Promise((res,rej) => {
    res('Resolved promise - 1');
})

promise7
.then((res) => {
    console.log(res);
    return "OK";
})
.then((res1) => {
    console.log(res1);
})
*/
/*
// 9

let promise3 = new Promise((res,rej) => {
    res('Resolved promise - 1');
})

promise3       
.then((res) => {
    console.log(res);
    return res;
})
.then((res1) => {
    console.log('Resolved promise - 2');
})
*/

/*
// 10

let promise4 = new Promise((res,rej) => {
    res('Resolved promise - 1');
})

promise4
.then((res) => {
    console.log(res);
    return res;
})
.then((res1) => {
    console.log(res1);
})
*/



/*
// 11

let promise = new Promise((res,rej) => {
    res('Resolved promise - 1');
})

promise
.then((res) => {
   console.log(res);
})
.then((res1) => {
    console.log(res1);
})
*/

/*
// 12

let pr = new Promise((res, rej) => {
    rej('ku')
})

pr
    .then(() => console.log(1))
    .catch(() => console.log(2))
    .catch(() => console.log(3))
    .then(() => console.log(4))
    .then(() => console.log(5))
    */