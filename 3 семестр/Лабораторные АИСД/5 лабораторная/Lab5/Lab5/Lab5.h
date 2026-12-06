#pragma once
#include <iostream>

void PrimAlgorithm(int start);
void KaskalAlgorithm();
int GetCyclomaticNumber(int v,int h);
int findConnectedComponent(int z);
void merge(int i, int j);

const int N = 8;
int visited[N];  // Для Краскала

int graph[N][N] = {
			{INT_MAX, 2, INT_MAX, 8, 2, INT_MAX, INT_MAX, INT_MAX},		// 1
			{2, INT_MAX, 3, 10, 5, INT_MAX, INT_MAX, INT_MAX},			// 2
			{INT_MAX, 3, INT_MAX, INT_MAX, 12, INT_MAX, INT_MAX, 7},	// 3
			{8, 10, INT_MAX, INT_MAX, 14, 3, 1, INT_MAX},				// 4
			{2, 5, 12, 14, INT_MAX, 11, 4, 8},							// 5
			{INT_MAX, INT_MAX, INT_MAX, 3, 11, INT_MAX, 6, INT_MAX},	// 6
			{INT_MAX, INT_MAX, INT_MAX, 1, 4, 6, INT_MAX, 9},			// 7
			{INT_MAX, INT_MAX, 7, INT_MAX, 8, INT_MAX, 9, INT_MAX},		// 8
};
