// --- main  
//    наибольшая общая подпоследовательность   
#include "stdafx.h"
#include <chrono>
using namespace std::chrono;
#include <iostream>
#include "LSH.h"

int _tmain(int argc, _TCHAR* argv[])
{
    setlocale(LC_ALL, "rus");

    char z[100] = "";
    char x[] = "BXWAFRE",
        y[] = "XCDUFR";
    auto start_rec = high_resolution_clock::now();
    int l = lcsd(x, y, z);
    auto end_rec = high_resolution_clock::now();
    std::cout << std::endl
        << "-- наибольшая общая подпоследовательость - LCS(динамическое"
        << "программирование)" << std::endl;
    std::cout << std::endl << "последовательость X: " << x;
    std::cout << std::endl << "последовательость Y: " << y;
    std::cout << std::endl << "                LCS: " << z;
    std::cout << std::endl << "          длина LCS: " << l;
    std::cout << std::endl;
    auto duration_rec = duration_cast<microseconds>(end_rec - start_rec);
    std::cout << "Время выполнения: " << duration_rec.count() << " микросекунд" << std::endl << std::endl;
    system("pause");
    return 0;
}
