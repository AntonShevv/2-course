#include "Header.h"
#include "Windows.h"

int main()
{
    SetConsoleCP(1251);
    SetConsoleOutputCP(1251);
    string text;

    cout << "Введите текст произвольной длины " << '\n';
    getline(cin, text);

    buildHuffmanTree(text);
    return 0;
}


Node* createNode(char symbol, int frequency, Node* left, Node* right)
{
    Node* node = new Node();
    node->symbol = symbol;
    node->frequency = frequency;
    node->left = left;
    node->right = right;

    return node;
}

void encode(Node* root, string code, map<char, string>& huffmanCodes)
{
    if (root == nullptr)
        return;

    if (!root->left && !root->right)
    {
        huffmanCodes[root->symbol] = code;
    }


    encode(root->left, code + "0", huffmanCodes);
    encode(root->right, code + "1", huffmanCodes);

}

string decode(Node* root, string encodedString) {
    string decodedString;
    Node* current = root;

    for (char bit : encodedString) 
    {
        if (bit == '0')
        {
            current = current->left;
        }
        else
        {
            current = current->right;
        }
      
        if (!current->left && !current->right) 
        {
            decodedString += current->symbol;
            current = root;
        }
    }

    return decodedString;
}


void buildHuffmanTree(string text) {
    map<char, int> characterFrequencies;

    for (char character : text)
    {
        characterFrequencies[character]++;
    }
    
    cout << "Таблица встречаемости символов в тексте в процентном варианте" << endl;

    for (auto frequency : characterFrequencies) 
    {
        cout << frequency.first << " — " << 
            frequency.second * 100 / text.length() << "%" << endl;
    }
    cout << endl;

    priority_queue<Node*, vector<Node*>, Comparator> priorityQueue;

    for (auto frequency : characterFrequencies)
    {
        priorityQueue.push(createNode(frequency.first, frequency.second, nullptr, nullptr));
    }
        
    while (priorityQueue.size() > 1) {
        Node* left = priorityQueue.top();
        priorityQueue.pop();

        Node* right = priorityQueue.top();
        priorityQueue.pop();

        int sum = left->frequency + right->frequency;
        priorityQueue.push(createNode('\0', sum, left, right));
    }

    Node* root = priorityQueue.top();
    map<char, string> huffmanCodes;

    encode(root, "", huffmanCodes);

    cout << "Коды каждого символа\n";
    for (auto code : huffmanCodes)
    {
        cout << code.first << " - " << code.second << '\n';
    }


    string encodedString;

    for (char character : text)
    {
        encodedString += huffmanCodes[character];
    }
       
    cout << "\nЗакодированная строка \n" << encodedString << '\n';

    string decodedString = decode(root, encodedString);

    cout << "\nРаскодированная строка \n" << decodedString << '\n';
}
