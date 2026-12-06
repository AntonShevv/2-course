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

const { state: {
    profilePage: {
        posts: [
            { id: postId1, message: postMessage1, likesCount: postLikesCount1 },
            { id: postId2, message: postMessage2, likesCount: postLikesCount2 }
        ],
        newPostText
    },
    dialogsPage: {
        dialogs: [
            { id: dialogId1, name: dialogName1 },
            { id: dialogId2, name: dialogName2 },
            { id: dialogId3, name: dialogName3 },
            { id: dialogId4, name: dialogName4 }
        ],
        messages: [
            { id: messageId1, message: messageMessage1 },
            { id: messageId2, message: messageMessage2 },
            { id: messageId3, message: messageMessage3 }
        ]
    },
    sidebar
} } = store;

const posts = [
    { id: postId1, message: postMessage1, likesCount: postLikesCount1 },
    { id: postId2, message: postMessage2, likesCount: postLikesCount2 }
]

posts.forEach((value) => {
    console.log(value.likesCount);
})

const messages = [
    { id: messageId1, message: messageMessage1 },
    { id: messageId2, message: messageMessage2 },
    { id: messageId3, message: messageMessage3 }
]

messages.map((value) => {
    value.message = "Hello user";
})

console.log(messages);

const dialogs = [
    { id: dialogId1, name: dialogName1 },
    { id: dialogId2, name: dialogName2 },
    { id: dialogId3, name: dialogName3 },
    { id: dialogId4, name: dialogName4 }
]

dialogs.map((value) => {
    if (value.id % 2 === 0) {
        console.log(value);
    }
})

