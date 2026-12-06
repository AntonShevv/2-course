console.log('1 задание');

let user = {
    name: 'Masha',
    age: 21
};

let userFullCopy = { ...user };

userFullCopy.name = 'Misha';

console.log("Копия" , userFullCopy);
console.log("Оригинал", user);








console.log('2 задание');
let numbers = [1, 2, 3];
let numbersFullCope = [...numbers];

numbersFullCope[0] = 10;

console.log("Копия" ,numbersFullCope);
console.log("Оригинал" ,numbers);







console.log('3 задание');
let user1 = {
    name: 'Masha',
    age: 23,
    location: {
        city: 'Minsk',
        county: 'Belarus'
    }
};

let user1FullCopy = { ...user1 };
user1FullCopy.location = { ...user1.location };
user1FullCopy.location.city = 'Grodno';

console.log("Копия" ,user1FullCopy);
console.log("Оригинал" ,user1);






console.log('4 задание');
let user2 = {
    name: 'Masha',
    age: 28,
    skills: ["HTML", "CSS", "Javascript", "React"]
};

let user2FullCopy = { ...user2 };
user2FullCopy.skills = [...user2.skills];

user2FullCopy.skills[0] = "Vue";

console.log("Копия" ,user2FullCopy);
console.log("Оригинал" ,user2);






console.log('5 задание');
const array = [
    { id: 1, name: 'Vasya', group: 10 },
    { id: 2, name: 'Ivan', group: 11 },
    { id: 3, name: 'Masha', group: 12 },
    { id: 4, name: 'Petya', group: 10 },
    { id: 5, name: 'Kira', group: 11 },
]

let arrayFullCopy = [...array];
arrayFullCopy = array.map(item => ({ ...item }));

arrayFullCopy[0].id = 5;

console.log("Копия" ,arrayFullCopy);
console.log("Оригинал" ,array);







console.log('6 задание');
let user4 = {
    name: 'Masha',
    age: 19,
    studies: {
        university: 'BSTU',
        speciality: 'designer',
        year: 2020,
        exams: {
            maths: true,
            programming: false
        }
    }
};

let user4FullCopy = { ...user4 };
user4FullCopy.studies = { ...user4.studies };
user4FullCopy.studies.exams = { ...user4.studies.exams };

user4FullCopy.studies.exams.maths = false;

console.log("Копия" ,user4FullCopy);
console.log("Оригинал" ,user4);









console.log('7 задание');
let user5 = {
    name: 'Masha',
    age: 22,
    studies: {
        university: 'BSTU',
        speciality: 'designer',
        year: 2020,
        department: {
            faculty: 'FIT',
            group: 10,
        },
        exams: [
            { maths: true, mark: 8 },
            { programming: false, mark: 4 },
        ]
    }
};

let user5FullCopy = { ...user5 };
user5FullCopy.studies = { ...user5.studies };
user5FullCopy.studies.department = { ...user5.studies.department };
user5FullCopy.studies.exams = [...user5.studies.exams];
user5FullCopy.studies.exams[0] = {...user5.studies.exams[0]};
user5FullCopy.studies.exams[1] = {...user5.studies.exams[1]};

user5FullCopy.studies.department.group = 12;
user5FullCopy.studies.exams[1].mark = 10;

console.log("Копия" ,user5FullCopy);
console.log("Оригинал" ,user5);







console.log('8 задание');
let user6 = {
    name: 'Masha',
    age: 21,
    studies: {
        university: 'BSTU',
        speciality: 'designer',
        year: 2020,
        department: {
            faculty: 'FIT',
            group: 10,
        },
        exams: [
            {
                maths: true,
                mark: 8,
                professor: {
                    name: 'Ivan Ivanov',
                    degree: 'PhD'
                }
            },
            {
                programming: true,
                mark: 10,
                professor: {
                    name: 'Petr Petrov',
                    degree: 'PhD'
                }
            },
        ]
    }
};

let user6FullCopy = { ...user6 };
user6FullCopy.studies = { ...user6.studies };
user6FullCopy.studies.department = { ...user6.studies.department };
user6FullCopy.studies.exams = [...user6.studies.exams];
user6FullCopy.studies.exams[0] = {...user6.studies.exams[0]};
user6FullCopy.studies.exams[1] = {...user6.studies.exams[1]};
user6FullCopy.studies.exams[0].professor = {...user6.studies.exams[0].professor};
user6FullCopy.studies.exams[1].professor = {...user6.studies.exams[1].professor};
user6FullCopy.studies.exams[0].professor.name = 'Anon Ivanov';

console.log("Копия" ,user6FullCopy);
console.log("Оригинал" ,user6);










console.log('9 задание');
let user7 = {
    name: 'Masha',
    age: 20,
    studies: {
        university: 'BSTU',
        speciality: 'designer',
        year: 2020,
        department: {
            faculty: 'FIT',
            group: 10,
        },
        exams: [
            {
                maths: true,
                mark: 8,
                professor: {
                    name: 'Ivan Ivanov',
                    degree: 'PhD',
                    articles: [
                        {title: "About HTML", pagesNumber: 3},
                        {title: "About CSS", pagesNumber: 5},
                        {title: "About JavaScript", pagesNumber: 1},
                    ]
                }
            },
            {
                programming: true,
                mark: 10,
                professor: {
                    name: 'Petr Ivanov',
                    degree: 'PhD',
                    articles: [
                        {title: "About HTML", pagesNumber: 3},
                        {title: "About CSS", pagesNumber: 5},
                        {title: "About JavaScript", pagesNumber: 1},
                    ]
                }
            },
        ]
    }
};

let user7FullCopy = { ...user7 };
user7FullCopy.studies = { ...user7.studies };
user7FullCopy.studies.department = { ...user7.studies.department };
user7FullCopy.studies.exams = user7.studies.exams.map(exam => ({
    ...exam,
    professor: {
        ...exam.professor,
        articles: exam.professor.articles.map(article => ({ ...article }))
    }
}));

user7FullCopy.studies.exams[1].professor.articles[1].pagesNumber = 3;
console.log("Копия" ,user7FullCopy);
console.log("Оригинал" ,user7);







console.log('10 задание');
let store = {
    state: { // 1 уровень
        profilePage: { // 2 уровень
            posts: [ // 3 уровень
                { id: 1, message: 'Hi', likesCount: 12 },
                { id: 2, message: 'By', likesCount: 1 },
            ],
            newPostText: 'About me',
        },
        dialogsPage: {
            dialogs: [
                { id: 1, name: 'Valera' },
                { id: 2, name: 'Andrey' },
                { id: 3, name: 'Sasha' },
                { id: 4, name: 'Viktor' },
            ],
            messages: [
                { id: 1, message: 'hi' },
                { id: 2, message: 'hi hi' },
                { id: 3, message: 'hi hi hi' },
            ],
        },
        sidebar: [],
    },
}

let storeFullCopy = { ...store };
storeFullCopy.state = { ...store.state };
storeFullCopy.state.profilePage = { ...store.state.profilePage };
storeFullCopy.state.profilePage.posts = store.state.profilePage.posts.map(post => ({ ...post }));
storeFullCopy.state.dialogsPage = { ...store.state.dialogsPage };
storeFullCopy.state.dialogsPage.dialogs = store.state.dialogsPage.dialogs.map(dialog => ({ ...dialog }));
storeFullCopy.state.dialogsPage.messages = store.state.dialogsPage.messages.map(message => ({ ...message }));


storeFullCopy.state.dialogsPage.messages.forEach(message => {
    message.message = "Hello";
});

console.log("Копия" ,storeFullCopy);
console.log("Оригинал" ,store);
