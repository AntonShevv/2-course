let user = {
    name : "Ivan",
    age : 19
}

let admin = {
    ...user,
    password : 1234,
    access : true,
};

console.log(user);
console.log(admin);