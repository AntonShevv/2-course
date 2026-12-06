#pragma once
#include <iostream>
#include <string>
#include <queue>
#include <map>

using namespace std;
struct Node
{
	char symbol;
	int frequency;
	Node* left;
	Node* right;
};
struct Comparator
{
	bool operator()(Node* left, Node* right)
	{
		return left->frequency > right->frequency;
	}
};
Node* createNode(char symbol, int frequency, Node* left, Node* right);
void encode(Node* root, string code, map<char, string>& huffmanCodes);
void buildHuffmanTree(string text);