var __extends = (this && this.__extends) || (function () {
    var extendStatics = function (d, b) {
        extendStatics = Object.setPrototypeOf ||
            ({ __proto__: [] } instanceof Array && function (d, b) { d.__proto__ = b; }) ||
            function (d, b) { for (var p in b) if (Object.prototype.hasOwnProperty.call(b, p)) d[p] = b[p]; };
        return extendStatics(d, b);
    };
    return function (d, b) {
        if (typeof b !== "function" && b !== null)
            throw new TypeError("Class extends value " + String(b) + " is not a constructor or null");
        extendStatics(d, b);
        function __() { this.constructor = d; }
        d.prototype = b === null ? Object.create(b) : (__.prototype = b.prototype, new __());
    };
})();
var __spreadArray = (this && this.__spreadArray) || function (to, from, pack) {
    if (pack || arguments.length === 2) for (var i = 0, l = from.length, ar; i < l; i++) {
        if (ar || !(i in from)) {
            if (!ar) ar = Array.prototype.slice.call(from, 0, i);
            ar[i] = from[i];
        }
    }
    return to.concat(ar || Array.prototype.slice.call(from));
};
console.log("1 задание");
var BaseUser = /** @class */ (function () {
    function BaseUser(id, name) {
        this.id = id;
        this.name = name;
    }
    return BaseUser;
}());
var Guest = /** @class */ (function (_super) {
    __extends(Guest, _super);
    function Guest() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    Guest.prototype.getRole = function () {
        return "Guest";
    };
    Guest.prototype.getPermissions = function () {
        return ["Просмотр контента"];
    };
    return Guest;
}(BaseUser));
var User = /** @class */ (function (_super) {
    __extends(User, _super);
    function User() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    User.prototype.getRole = function () {
        return "User";
    };
    User.prototype.getPermissions = function () {
        return ["Просмотр контента", "Добавление комментариев"];
    };
    return User;
}(BaseUser));
var Admin = /** @class */ (function (_super) {
    __extends(Admin, _super);
    function Admin() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    Admin.prototype.getRole = function () {
        return "Admin";
    };
    Admin.prototype.getPermissions = function () {
        return ["Просмотр контента", "Добавление комментариев", "Удаление комментариев", "Управление пользователями"];
    };
    return Admin;
}(BaseUser));
var guest = new Guest(1, "Аноним");
console.log(guest.getPermissions());
var admin = new Admin(3, "Мария");
console.log(admin.getPermissions());
// 2
console.log("2 задание");
var HTMLReport = /** @class */ (function () {
    function HTMLReport(title, content) {
        this.title = title;
        this.content = content;
    }
    HTMLReport.prototype.generate = function () {
        return "<h1>".concat(this.title, "</h1><p>").concat(this.content, "</p>");
    };
    return HTMLReport;
}());
var JSONReport = /** @class */ (function () {
    function JSONReport(title, content) {
        this.title = title;
        this.content = content;
    }
    JSONReport.prototype.generate = function () {
        return { title: this.title, content: this.content };
    };
    return JSONReport;
}());
var report1 = new HTMLReport("Отчет 1", "Содержание отчета");
console.log(report1.generate());
var report2 = new JSONReport("Отчет 2", "Содержание отчета");
console.log(report2.generate());
// 3
console.log("3 задание");
var Cacher = /** @class */ (function () {
    function Cacher() {
        this.data = {};
    }
    Cacher.prototype.add = function (key, value, ttl) {
        var _this = this;
        var expiresAt = Date.now() + ttl;
        this.data[key] = { value: value, expiresAt: expiresAt };
        setTimeout(function () { return delete _this.data[key]; }, ttl);
    };
    Cacher.prototype.get = function (key) {
        var entry = this.data[key];
        if (!entry || Date.now() > entry.expiresAt) {
            delete this.data[key];
            return null;
        }
        return entry.value;
    };
    Cacher.prototype.clearExpired = function () {
        var now = Date.now();
        for (var key in this.data) {
            if (this.data.hasOwnProperty(key)) {
                var entry = this.data[key];
                if (entry.expiresAt <= now) {
                    delete this.data[key];
                }
            }
        }
    };
    return Cacher;
}());
var cache = new Cacher();
cache.add("price", 100, 5000);
console.log(cache.get("price"));
setTimeout(function () { return console.log(cache.get("price")); }, 6000);
// 4
console.log("4 задание");
function createInstance(cls) {
    var args = [];
    for (var _i = 1; _i < arguments.length; _i++) {
        args[_i - 1] = arguments[_i];
    }
    return new (cls.bind.apply(cls, __spreadArray([void 0], args, false)))();
}
var Product = /** @class */ (function () {
    function Product(name, price) {
        this.name = name;
        this.price = price;
    }
    return Product;
}());
var p = createInstance(Product, "Телефон", 50000);
console.log(p);
// 5
console.log("5 задание");
var LogLevel;
(function (LogLevel) {
    LogLevel["INFO"] = "INFO";
    LogLevel["WARNING"] = "WARNING";
    LogLevel["ERROR"] = "ERROR";
})(LogLevel || (LogLevel = {}));
function logEvent(event) {
    var timestamp = event[0], level = event[1], message = event[2];
    console.log("[".concat(timestamp.toISOString(), "] [").concat(level, "]: ").concat(message));
}
logEvent([new Date(), LogLevel.INFO, "Система запущена"]);
// 6
console.log("6 задание");
var HttpStatus;
(function (HttpStatus) {
    HttpStatus[HttpStatus["Success"] = 200] = "Success";
    HttpStatus[HttpStatus["Error"] = 400] = "Error";
    HttpStatus[HttpStatus["Error2"] = 401] = "Error2";
    HttpStatus[HttpStatus["OK"] = 500] = "OK";
})(HttpStatus || (HttpStatus = {}));
function success(data) {
    return [HttpStatus.Success, data];
}
function error(message, status) {
    return [status, null, message];
}
var res1 = success({ user: "Андрей" });
console.log(res1);
var res2 = error("Не найдено", HttpStatus.Error);
console.log(res2);
