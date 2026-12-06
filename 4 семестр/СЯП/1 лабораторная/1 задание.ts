function createPhoneNumber(numbers: number[]): string {
    let resultString: string = "(";

    for (let i: number = 0; i < 10; i++) {
        if (i === 3) {
            resultString += ')';
            resultString += ' ';
        }

        if (i === 6) {
            resultString += '-';
        }

        resultString += numbers[i];
    }

    return resultString;
}

console.log("1 задание");
console.log(createPhoneNumber([1, 2, 3, 4, 5, 6, 7, 8, 9, 0]));



class Challenge {
    static solution(number1: number): number {
        if (number1 < 0) {
            return 0;
        }

        let sum: number = 0;

        for (let i: number = 0; i < number1; i++) {
            if (i % 3 === 0 && i % 5 === 0) {
                sum += i;
                continue;
            }

            if (i % 3 === 0) {
                sum += i;
            }

            if (i % 5 === 0) {
                sum += i;
            }
        }

        return sum;
    }
}
console.log("2 задание");
console.log(Challenge.solution(10));


function shiftArr(nums: number[], k: number): void {
    let n = nums.length;
    k %= n;

    for (let i = 0; i < k; i++) {
        let last: number = nums.pop()!;
        nums.unshift(last);
    }
}

let nums: Array<number> = [1, 2, 3, 4, 5, 6, 7];
let k: number = 1;
shiftArr(nums, k);
console.log("3 задание");
console.log(nums);

let median:number = 0;

function getMedian(nums1: number[], nums2: number[]): void {
    let concatArr: number[] = nums1.concat(nums2);
    concatArr.sort((a: number, b: number) => a - b);

    let len: number = concatArr.length;
    let middle: number = Math.floor(len / 2);

    if (len % 2 === 0) {
        median = (concatArr[middle - 1] + concatArr[middle]) / 2;
    } else {
        median = concatArr[middle];
    }
}

const nums1: number[] = [1, 3];
const nums2: number[] = [2];
const nums3: number[] = [1, 2];
const nums4: number[] = [3, 4];

console.log("4 задание");
console.log(getMedian(nums1, nums2));
console.log(median);
console.log(getMedian(nums3, nums4));
console.log(median);