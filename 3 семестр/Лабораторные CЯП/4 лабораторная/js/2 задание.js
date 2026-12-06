const students = new Set();

function Add(student) {
    students.add(student);
    console.log("Студент был успешно добавлен");
}

function Del(studentId) {
    for (const student of students) {
        if (student.studentId === studentId) {
            students.delete(student);
            console.log("Студент удалён");
            return;
        }
    }
    console.log("Студента с таким номером нет");
}

function Filter(group) {
    console.log(`Студенты из группы ${group}`);
    for (const student of students) {
        if (student.group === group) {
            console.log(student);
        }
    }
}

function Sort() {
    const sortedStudents = [...students].sort((a, b) => a.studentId - b.studentId);
    console.log("Студенты, отсортированные по номеру зачетки:");
    for (const student of sortedStudents) {
        console.log(student);
    }
}

const student1 = {
    studentId: 13245,
    group: 6,
    name: "Ivan Ivanov"
};

const student2 = {
    studentId: 42321142,
    group: 6,
    name: "Dima Ivanov"
};

const student3 = {
    studentId: 123,
    group: 6,
    name: "Anton Ivanov"
};

const student4 = {
    studentId: 98,
    group: 9,
    name: "Sasha Ivanov"
};

Add(student1);
Add(student2);
Add(student3);
Add(student4);
Del(13245);
Del(1);

console.log(students);

Filter(6);
Sort();
