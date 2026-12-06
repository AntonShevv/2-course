.586P
.MODEL FLAT, STDCALL
includelib kernel32.lib
includelib libucrt.lib
includelib ..\Debug\Library.lib
EXTRN lexcompare: PROC
EXTRN getcurrentdate: PROC
EXTRN ConsoleInt: PROC
EXTRN ConsoleStr: PROC
EXTRN ConsolePause: proc
ExitProcess PROTO : DWORD

.STACK 4096
.CONST
	L1 db 't' , 0
	L2 dd -1500819755
	L3 dd 12
	L4 dd 12
	L5 dd -20
	L6 dd 2
	L7 dd 5
	L8 dd 10
	L9 db 'str1' , 0
	L10 db 'num1 greatorequal than num2' , 0
	L11 db 'num1 lowerorequal than num2' , 0
	L12 dd -1
	L13 dd -1
	L14 db 'n1 equal nb1' , 0
	L15 dd 3
	L16 dd -11
	L17 db 'b11 notequal n11' , 0

.DATA

	buffer BYTE 256 dup(0)
	result_sum DD 0
	result_compare DD 0
	ch1_start DD ?
	num1_start DD 0
	num2_start DD 0
	result_start DD 0
	num3_start DD 0
	result2_start DD 0
	str1_start DD ?
	str2_start DD ?
	str3_start DD ?
	compar_start DD 0
	strf_start DD ?

.CODE

sum PROC one_sum : DWORD , two_sum : DWORD 

push one_sum
push two_sum
pop EBX
pop EAX
add EAX, EBX
push EAX
pop result_sum

mov eax, result_sum
ret
sum ENDP

compare PROC one_compare : DWORD , two_compare : DWORD 

push one_compare
push two_compare
pop EBX
pop EAX
cmp EAX, EBX
je true2
mov EAX, 0
jmp end2
true2:
mov EAX, 1
end2:
push EAX
pop result_compare

mov eax, result_compare
ret
compare ENDP


main PROC
START:

push offset L1
pop ch1_start

mov EAX,  ch1_start
push EAX
call ConsoleStr

push L2
pop num1_start

push L3
push L4
call compare
push EAX
pop num2_start

mov EAX, num2_start
push EAX
call ConsoleInt

push num1_start
push num2_start
pop EBX
pop EAX
cmp EAX, EBX
jg true3
mov EAX, 0
jmp end3
true3:
mov EAX, 1
end3:
push EAX
pop result_start

mov EAX, result_start
push EAX
call ConsoleInt

push L5
pop num3_start

push L6
push result_start
push num2_start
call sum
push EAX
pop EBX
pop EAX
sub EAX, EBX
push EAX
push num2_start
push L6
pop EBX
pop EAX
sub EAX, EBX
push EAX
pop EBX
pop EAX
add EAX, EBX
push EAX
push L7
push L8
pop EBX
pop EAX
add EAX, EBX
push EAX
pop EBX
pop EAX
sub EAX, EBX
push EAX
pop result2_start

mov EAX, result2_start
push EAX
call ConsoleInt

push offset L9
pop str1_start

push offset L9
pop str2_start

push offset buffer
call getcurrentdate
push EAX
pop str3_start

mov EAX, str3_start
push EAX
call ConsoleStr

push str1_start
push str2_start
call lexcompare
push EAX
pop compar_start

push offset buffer
call getcurrentdate
push EAX
pop strf_start

mov EAX, compar_start
push EAX
call ConsoleInt


mov EAX,num1_start
mov EBX, num2_start
cmp EAX, EBX
jge true9

jmp exit9

true9:
mov EAX, offset L10
push EAX
call ConsoleStr


exit9:

mov EAX,num1_start
mov EBX, num2_start
cmp EAX, EBX
jle true10

jmp exit10

true10:
mov EAX, offset L11
push EAX
call ConsoleStr


exit10:

mov EAX,L12
mov EBX, L13
cmp EAX, EBX
je true11

jmp exit11

true11:
mov EAX, offset L14
push EAX
call ConsoleStr


exit11:

mov EAX,L15
mov EBX, L16
cmp EAX, EBX
jne true12

jmp exit12

true12:
mov EAX, offset L17
push EAX
call ConsoleStr


exit12:
push 0
call ConsolePause
call ExitProcess
main ENDP
end main