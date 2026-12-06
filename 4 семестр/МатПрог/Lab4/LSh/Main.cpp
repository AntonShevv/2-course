// - main  
// -- вычисления длины LCS 
#include "stdafx.h"
#include <chrono>
using namespace std::chrono;
int _tmain(int argc, _TCHAR* argv[])
{
    setlocale(LC_ALL, "rus");
    char X[] = "BXWAFRE", Y[] = "XCDUFR";
    std::cout << std::endl << "-- вычисление длины LCS для X и Y(рекурсия)";
    std::cout << std::endl << "-- последовательность X: " << X;
    std::cout << std::endl << "-- последовательность Y: " << Y;
    clock_t t1 = 0, t2 = 0;
    // Замер времени для рекурсивного метода
    auto start_rec = high_resolution_clock::now();
    int s = lcs(
        sizeof(X) - 1,  // длина   последовательности  X   
        "BXWAFRE",       // последовательность X
        sizeof(Y) - 1,  // длина   последовательности  Y
        "XCDUFR"       // последовательность Y
    );
    auto end_rec = high_resolution_clock::now();
    auto duration_rec = duration_cast<microseconds>(end_rec - start_rec);
    std::cout << std::endl << "-- длина LCS: " << s << std::endl;
    std::cout << "Время выполнения: " << duration_rec.count() << " микросекунд" << std::endl << std::endl;
    system("pause");
    return 0;
}
