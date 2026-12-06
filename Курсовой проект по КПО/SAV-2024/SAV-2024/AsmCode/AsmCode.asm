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
	L2 dd 6
	L3 dd 2
	L4 dd -20
	L5 dd 5
	L6 dd 10
	L7 db 'str1' , 0
	L8 db 'num1 greatorequal than num2' , 0
	L9 db 'true' , 0
	L10 dd 1
	L11 db 'true1' , 0
	L12 db 'num1 lowerorequal than num2' , 0
	L13 db 'false' , 0
	L14 dd -1
	L15 dd -1
	L16 db 'n1 equal nb1' , 0
	L17 dd 3
	L18 dd -11
	L19 db 'b11 notequal n11' , 0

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

push L4
pop num3_start

push L3
push result_start
push num2_start
call sum
push EAX
pop EBX
pop EAX
sub EAX, EBX
push EAX
push num2_start
push L3
pop EBX
pop EAX
sub EAX, EBX
push EAX
pop EBX
pop EAX
add EAX, EBX
push EAX
push L5
push L6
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

push offset L7
pop str1_start

push offset L7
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
mov EAX, offset L8
push EAX
call ConsoleStr

mov EAX, offset L9
push EAX
call ConsoleStr


mov EAX,L10
mov EBX, 1
sub EAX, EBX
je true10
jmp exit10

true10:
mov EAX, offset L11
push EAX
call ConsoleStr


exit10:

exit9:

mov EAX,num1_start
mov EBX, num2_start
cmp EAX, EBX
jle true11

jmp exit11

true11:
mov EAX, offset L12
push EAX
call ConsoleStr

mov EAX, offset L13
push EAX
call ConsoleStr


exit11:

mov EAX,L14
mov EBX, L15
cmp EAX, EBX
je true12

jmp exit12

true12:
mov EAX, offset L16
push EAX
call ConsoleStr


exit12:

mov EAX,L17
mov EBX, L18
cmp EAX, EBX
jne true13

jmp exit13

true13:
mov EAX, offset L19
push EAX
call ConsoleStr


exit13:
push 0
call ConsolePause
call ExitProcess
main ENDP
end main