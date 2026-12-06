let cityCheck = document.getElementById('city');
let checkButton = document.getElementById('check');
let body = document.querySelector('body');

checkButton.addEventListener('click', () => {
    if(cityCheck !== 'Минск'){
       let answer = confirm("Вы уверены в этом городе?");
       if(!answer)
       {
            body.style.backgroundColor = 'red';
       }
    }
})
console.log(cityCheck);

