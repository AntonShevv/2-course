#pragma once
#include <iostream> 
#include <vector>
#include <algorithm>
#include <ctime>
#include <limits.h>
#include <Windows.h>

using namespace std;

#define V 8

/*int graph[V][V] = {
	{ INT_MAX, 25, 40, 31, 27 },
	{ 5, INT_MAX, 17, 30, 25 },
	{ 19, 15, INT_MAX, 6, 1 },
	{ 9, 50, 24, INT_MAX, 6 },
	{ 22, 8, 7, 10, INT_MAX }
};*/


int graph[V][V] = {
	{ INT_MAX, 23, 13, 10, 26, 15, 26, 54 },	// 1
	{ 24, INT_MAX, 16, 26, 25, 21, 28, 18  },	// 2
	{ 17, 6, INT_MAX, 6, 5, 14, 23, 12  },		// 3
	{ 9, 18, 24, INT_MAX, 6 , 2, 41, 25 },		// 4
	{ 24, 21, 5, 10, INT_MAX, 16, 12, 13  },	// 5
	{ 2, 15, 19, 10, 17, INT_MAX, 21, 24 },		// 6
	{ 12, 27, 12, 10, 28 , 31, INT_MAX, 15},	// 7
	{ 23, 13, 28, 10, 24, 31, 21, INT_MAX }		// 8
};

// 23 + 28 + 15 + 24 + 5 + 6 + 2 + 2
struct InformationOfGen
{
	string genome;
	int cost;
};


int getRandomNumber(int start, int end);
string mutateGen(string genome);
bool isRepeat(string str, char ch);
string createGenome();
int getCostOfGenome(string genome);
void geneticAlgorthm(int graph[V][V]);