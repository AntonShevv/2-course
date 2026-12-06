console.log("1 задание");

abstract class BaseUser {
    constructor(public id: number, public name: string) { }
    abstract getRole(): string;
}

class Guest extends BaseUser {
    getRole(): string {
        return "Guest";
    }

    getPermissions(): string[] {
        return ["Просмотр контента"];
    }
}

class User extends BaseUser {
    getRole(): string {
        return "User";
    }

    getPermissions(): string[] {
        return ["Просмотр контента", "Добавление комментариев"];
    }
}

class Admin extends BaseUser {
    getRole(): string {
        return "Admin";
    }

    getPermissions(): string[] {
        return ["Просмотр контента", "Добавление комментариев", "Удаление комментариев", "Управление пользователями"];
    }
}

const guest = new Guest(1, "Аноним");
console.log(guest.getPermissions());

const admin = new Admin(3, "Мария");
console.log(admin.getPermissions());




// 2
console.log("2 задание");

interface IReport {
    title: string;
    content: string;
    generate(): string | object;
}

class HTMLReport implements IReport {
    title: string;
    content: string;

    constructor(title: string, content: string) {
        this.title = title;
        this.content = content;
    }

    generate(): string {
        return `<h1>${this.title}</h1><p>${this.content}</p>`;
    }
}

class JSONReport implements IReport {
    title: string;
    content: string;

    constructor(title: string, content: string) {
        this.title = title;
        this.content = content;
    }

    generate(): object {
        return { title: this.title, content: this.content };
    }
}


const report1 = new HTMLReport("Отчет 1", "Содержание отчета");
console.log(report1.generate());


const report2 = new JSONReport("Отчет 2", "Содержание отчета");
console.log(report2.generate());



// 3
console.log("3 задание");
class Cacher<T> {
    data: {
        [key: string]:  {
            value: T;
            expiresAt: number
        }
    }  = {};
    

    add(key: string, value: T, ttl: number): void {
        const expiresAt = Date.now() + ttl;
        this.data[key] = { value, expiresAt };

        setTimeout(() => delete this.data[key], ttl);
    }

    get(key: string): T | null {
        const entry = this.data[key];

        if (!entry || Date.now() > entry.expiresAt) {
            delete this.data[key];
            return null;
        }

        return entry.value;
    }

    clearExpired(): void {
        const now = Date.now();

        for (const key in this.data) {
            if (this.data.hasOwnProperty(key)) {
                const entry = this.data[key];
                if (entry.expiresAt <= now) {
                    delete this.data[key];
                }
            }
        }
    }
}

const cache = new Cacher<number>();
cache.add("price", 100, 5000)
console.log(cache.get("price"));

setTimeout(() => console.log(cache.get("price")), 6000);



// 4
console.log("4 задание");

function createInstance<T>(cls: new (...args: any[]) => T, ...args: any[]): T {
    return new cls(...args);
}

class Product {
    constructor(public name: string, public price: number) { }
}

const p = createInstance(Product, "Телефон", 50000);
console.log(p);



// 5
console.log("5 задание");



enum LogLevel {
    INFO = "INFO",
    WARNING = "WARNING",
    ERROR = "ERROR",
}

type LogEntry = [timestamp: Date, level: LogLevel, message: string];

function logEvent(event: LogEntry): void {
    const [timestamp, level, message] = event;
    console.log(`[${timestamp.toISOString()}] [${level}]: ${message}`);
}

logEvent([new Date(), LogLevel.INFO, "Система запущена"]);


// 6
console.log("6 задание");



enum HttpStatus {
    Success = 200,
    Error = 400,
    Error2 = 401,
    OK = 500
}

type ApiResponse<T> = [status: HttpStatus, data: T | null, error?: string];

function success<T>(data: T): ApiResponse<T> {
    return [HttpStatus.Success, data];
}

function error(message: string, status: HttpStatus): ApiResponse<null> {
    return [status, null, message];
}


const res1 = success({ user: "Андрей" });
console.log(res1);

const res2 = error("Не найдено", HttpStatus.Error);
console.log(res2);
