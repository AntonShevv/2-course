function check(Students) {
    let Result = {};

    for (const student of Students) {
        const groupId = student.groupId;

        if (student.age > 17) {
            if (!Result[groupId]) {
                Result[groupId] = [];
            }
            Result[groupId].push(student);
        }
    }

    return Result;
}

let Students = [
    {name: "Антон", age: 18, groupId: 5},
    {name: "Иван", age: 16, groupId: 5},
    {name: "Артем", age: 19, groupId: 10},
    {name: "Дима", age: 16, groupId: 9}
]

let Result = check(Students);
console.log(Result);
