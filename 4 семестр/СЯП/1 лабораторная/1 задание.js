function createPhoneNumber(numbers) {
    var resultString = "(";
    for (var i = 0; i < 10; i++) {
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
var Challenge = /** @class */ (function () {
    function Challenge() {
    }
    Challenge.solution = function (number1) {
        if (number1 < 0) {
            return 0;
        }
        var sum = 0;
        for (var i = 0; i < number1; i++) {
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
    };
    return Challenge;
}());
console.log("2 задание");
console.log(Challenge.solution(10));
function shiftArr(nums, k) {
    var n = nums.length;
    k %= n;
    for (var i = 0; i < k; i++) {
        var last = nums.pop();
        nums.unshift(last);
    }
}
var nums = [1, 2, 3, 4, 5, 6, 7];
var k = 1;
shiftArr(nums, k);
console.log("3 задание");
console.log(nums);
var median = 0;
function getMedian(nums1, nums2) {
    var concatArr = nums1.concat(nums2);
    concatArr.sort(function (a, b) { return a - b; });
    var len = concatArr.length;
    var middle = Math.floor(len / 2);
    if (len % 2 === 0) {
        median = (concatArr[middle - 1] + concatArr[middle]) / 2;
    }
    else {
        median = concatArr[middle];
    }
}
var nums1 = [1, 3];
var nums2 = [2];
var nums3 = [1, 2];
var nums4 = [3, 4];
console.log("4 задание");
console.log(getMedian(nums1, nums2));
console.log(median);
console.log(getMedian(nums3, nums4));
console.log(median);
