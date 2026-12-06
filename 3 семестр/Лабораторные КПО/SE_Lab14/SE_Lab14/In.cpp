#include "stdafx.h"
#include "In.h"
#include "Error.h"

using namespace std;

namespace In
{
	IN getin(wchar_t infile[])
	{
		IN input_data;
		input_data.size = 0;
		input_data.lines = 1;
		input_data.ignor = 0;
		int column = 1;
		ifstream file_stream(infile);
		unsigned char* text_buffer = new unsigned char[IN_MAX_LEN_TEXT];

		if (!file_stream.is_open())
		{
			throw ERROR_THROW(110);
		}

		while (input_data.size < IN_MAX_LEN_TEXT)
		{
			char ch;
			file_stream.get(ch);
			unsigned char u_char = ch;

			if (file_stream.eof())
			{
				text_buffer[input_data.size] = '\0';
				break;
			}

			switch (input_data.code[u_char])
			{

			case input_data.T:
				text_buffer[input_data.size] = u_char;
				input_data.size++;
				column++;
				break;

			case input_data.I:
				input_data.ignor++;
				column++;
				break;

			case input_data.F:
				throw ERROR_THROW_IN(111, input_data.lines, column);
				break;

			default:
				text_buffer[input_data.size] = input_data.code[u_char];
				input_data.size++;
				column++;
				break;
			}

			if (u_char == IN_CODE_ENDL)
			{
				input_data.lines++;
				column = 1;
			}
		}

		input_data.text = text_buffer;
		return input_data;
	}
}
