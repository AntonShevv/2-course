#pragma once
#include <iostream>
#include <ctime>
#define COUNTOFHUMAN 100
#define COUNTOFKOROBKA 100


struct korobka
{
	int number;
};

void algorithm(int countOfRounds);

void randomHuman(int* number);
void randomKorobka(int* number);