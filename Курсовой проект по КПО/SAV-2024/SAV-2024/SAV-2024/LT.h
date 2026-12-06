#pragma once
#include "string"
#define LEXEMA_FIXSIZE	1
#define LT_MAXSIZE		4096
#define LT_TI_NULLIDX	0xffffffff
#define LEX_NUMBER		't'
#define LEX_STRING		't'
#define LEX_CHAR		't'
#define LEX_ID			'i'
#define LEX_LITERAL		'l'
#define LEX_FUNC		'f'
#define LEX_DEFINE		'd'
#define LEX_RET			'r'
#define LEX_OUT			'o'
#define LEX_WHEN		'w'
#define LEX_SEMICOLON	';'
#define LEX_COMMA		','
#define LEX_LEFTBRACE	'{'
#define LEX_BRACELET	'}'
#define LEX_STARTBLOCK  '['
#define LEX_ENDBLOCK    ']'
#define LEX_LEFTHESIS	'('
#define LEX_RIGHTHESIS	')'
#define LEX_BIGGER		'v'
#define LEX_LOWER		'v'
#define LEX_BIGGEROREQUAL		'v'
#define LEX_LOWEROREQUAL	'v'
#define LEX_PLUS		'v'
#define LEX_MINUS		'v'
#define LEX_PERCENT     'v'
#define LEX_EQUALITY    'v'
#define LEX_EQUAL       '='
#define LEX_START		's'
#define LEX_LOWER 		'v'
#define LEX_BAND     	'v'
#define LEX_BNOT        'v'

namespace LT
{

	struct Entry
	{
		char lexema; // лексема
		int sn;						// номер строки
		int idxLT;					// индекс в таблице лексем
		int indID;					// индес в таблицце индентификаторов
		char operatorValue;			// значение оператора дл€ операторов.
		int posWord;				// позици€ в строке
	};

	struct LexTable
	{
		int maxsize;				 // макс размер таблицы лексем
		int size;					 // текущий размер
		Entry* table; 				 // массив строк таблицы лексем
	};


	LexTable Create();

	void Add(
		LexTable& lextable,			 // экземпл€р табл лексем
		Entry entry					 // строка таблицы лексем
	);

	Entry GetEntry(					 // получить строку в таблицу лексем
		LexTable& lextable,			 // экземпл€р табл лексем
		int n						 // номер получаемой строки			
	);

	void Delete(LexTable& lextable); // удалить таблицу лексем

	void PrintTable(LexTable& lextable, const std::string& filePath);
};