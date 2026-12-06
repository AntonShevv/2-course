#include "stdafx.h"
#include <iostream>
#include <time.h>
#include <ctime>
#include <cmath>
#include <algorithm>
#include <iomanip>
#include <memory.h>
#include "Levenshtein.h"
#define sz1 300
#define sz2 200
#define N 6
using namespace std;
int main()
{
	setlocale(LC_ALL, "rus");


	clock_t t1 = 0, t2 = 0, t3 = 0, t4 = 0;
	srand(time(NULL));
	char* str1 = new char[300];
	char* str2 = new char[200];
	int i = 0;
	for (i; i < 200; i++)
	{
		str2[i] = (char)(rand() % 25 + 65);
		str1[i] = (char)(rand() % 25 + 65);
	}
	str2[i] = 0x00;
	for (i; i < 300; i++) str1[i] = (char)(rand() % 25 + 65);
	str1[i] = 0x00;

	std::cout << "Исходные строки: " << std::endl;
	std::cout << "Первая строка" << std::endl;
	std::cout << str1 << std::endl;
	std::cout << "Вторая строка" << std::endl;
	std::cout << str2 << std::endl;



	int lx = sizeof(str1);
	int ly = sizeof(str2);

	int s1_size[]{ sz1 / 25, sz1 / 20, sz1 / 15, sz1 / 10, sz1 / 5, sz1 / 2, sz1 };
	int s2_size[]{ sz2 / 25, sz2 / 20, sz2 / 15, sz2 / 10, sz2 / 5, sz2 / 2, sz2 };

	cout << "\n\n-- расстояние Левенштейна -----";
	cout << "\n\n--длина --- рекурсия -- дин.програм. ---\n";
	cout << levenshtein(3, "Раб", 5, "Барка") << endl;
	for (int i = 0; i < min(lx, ly); i++)
	{
		t1 = clock();
		levenshtein_r(s1_size[i], str1, s2_size[i], str2);
		t2 = clock();

		t3 = clock();
		levenshtein(s1_size[i], str1, s2_size[i], str2);
		t4 = clock();
		cout << right << setw(2) << s1_size[i] << "/" << setw(2) << s2_size[i]
			<< "        " << left << setw(10) << (t2 - t1)
				<< "   " << setw(10) << (t4 - t3) << endl;
	}
	
	system("pause");
	return 0;

}


