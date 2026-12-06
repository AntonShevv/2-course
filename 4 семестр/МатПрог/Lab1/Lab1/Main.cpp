#include "stdafx.h"

#define  CYCLE  1000000           

int _tmain(int argc, _TCHAR* argv[])
{
	setlocale(LC_ALL, "rus");
	double  av1 = 0, av2 = 0;
	clock_t  t1 = 0, t2 = 0;


	auxil::start();                         
	t1 = clock();                            
	for (int i = 0; i < CYCLE; i++)
	{
		av1 += (double)auxil::iget(-100, 100); 
		av2 += auxil::dget(-100, 100);       
	}
	t2 = clock();                          

	std::cout << std::endl << "количество циклов:         " << CYCLE;
	std::cout << std::endl << "среднее значение (int):    " << av1 / CYCLE;
	std::cout << std::endl << "среднее значение (double): " << av2 / CYCLE;
	std::cout << std::endl << "продолжительность (у.е):   " << (t2 - t1);
	std::cout << std::endl << "                  (сек):   "
		<< ((double)(t2 - t1)) / ((double)CLOCKS_PER_SEC);
	std::cout << std::endl;



	clock_t t3 = 0;
	clock_t t4 = 0;
	t3 = clock();
	long double res = Fib::Fibonachi(30);
	t4 = clock();

	std::cout <<"—амо число " <<  res;
	std::cout << std::endl << "продолжительность (у.е):   " << (t4 - t3);
	std::cout << "\nѕродолжительность (сек): "
		<< ((double)(t4 - t3)) / (double)CLOCKS_PER_SEC  << "\n";



	system("pause");

	return 0;
}