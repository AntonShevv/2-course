#pragma once
#include <iostream>

void FloydAlgorithm(void);
void Print();

const int N = 6;

int D[N][N] = {	
			{0, 28, 21, 59, 12, 27},			// 1
			{7, 0, 24, INT_MAX, 21, 9},			// 2
			{9, 32, 0, 13, 11, INT_MAX},		// 3
			{8, INT_MAX, 5, 0, 16, INT_MAX},	// 4
			{14, 13, 15, 10, 0, 22},			// 5
			{15, 18, INT_MAX, INT_MAX, 6, 0},	// 6
};

int S[N][N] = {
			{0, 2, 3, 4, 5, 6},	// 1
			{1, 0, 3, 4, 5, 6},	// 2
			{1, 2, 0, 4, 5, 6},	// 3
			{1, 2, 3, 0, 5, 6},	// 4
			{1, 2, 3, 4, 0, 6},	// 5
			{1, 2, 3, 4, 5, 0},	// 6
};
