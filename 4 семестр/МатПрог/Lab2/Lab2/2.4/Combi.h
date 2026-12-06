// Combi.h      
#pragma once 
namespace combi
{
    struct  permutation   
    {
        const static bool L = true; 
        const static bool R = false; 

        short  n,          
            * sset;         
        bool* dart;         
        permutation(short n = 1); 

        void reset();              

        __int64 getfirst();          
        __int64 getnext();           

        short ntx(short i);          
        unsigned __int64 np;        

        unsigned __int64 count() const;    
    };


    struct  subset       // генератор  множества всех подмножеств    
    {
        short  n,                // количество элементов исходного множества < 64  
            sn,               // количество элементов текущего  подмножества
            * sset;             // массив индексов текущего подмножества 
        unsigned __int64 mask;    // битовая маска  
        subset(short n = 1);      // конструктор(количество элементов исходного множества) 
        short getfirst();         // сформормировать массив индексов по битовой маске    
        short getnext();          // ++маска и сформировать массив индексов 
        short ntx(short i);       // получить i-й элемент массива индексов 
        unsigned __int64 count(); // вычислить общее количество подмножеств 
        void reset();             // сбросить генератор, начать сначала 
    };
};
