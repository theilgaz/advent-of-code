import { readFileSync } from "node:fs";

abstract class Button {
  abstract press(screen: number): number;

  static parse(label: string): Button {
    if (label === "oct") return new Octal();
    if (label === "bksp") return new Backspace();
    if (label.startsWith("*")) return new Multiply(Number(label.slice(1)));
    if (label.startsWith("/")) return new Divide(Number(label.slice(1)));
    if (label.includes("->")) {
      const [from, to] = label.split("->");
      return new Replace(from, to);
    }
    return new Append(label);
  }
}

class Append extends Button {
  digits: string;
  constructor(digits: string) { super(); this.digits = digits; }
  press(s: number) { return Number(s === 0 ? this.digits : s + this.digits); }
}

class Multiply extends Button {
  factor: number;
  constructor(factor: number) { super(); this.factor = factor; }
  press(s: number) { return s * this.factor; }
}

class Divide extends Button {
  divisor: number;
  constructor(divisor: number) { super(); this.divisor = divisor; }
  press(s: number) { return Math.floor(s / this.divisor); }
}

class Replace extends Button {
  from: string;
  to: string;
  constructor(from: string, to: string) { super(); this.from = from; this.to = to; }
  press(s: number) { return Number(String(s).replaceAll(this.from, this.to)); }
}

class Octal extends Button {
  press(s: number) { return Number(s.toString(8)); }
}

class Backspace extends Button {
  press(s: number) { return Math.floor(s / 10); }
}

class Microwave {
  buttons: Button[];
  maxValue: number;
  constructor(buttons: Button[], maxValue = Infinity) {
    this.buttons = buttons;
    this.maxValue = maxValue;
  }

  press(button: Button, screen: number) {
    const next = button.press(screen);
    return next > this.maxValue ? screen : next;
  }

  reachable(maxPresses = Infinity) {
    const seen = new Set([0]);
    let current = [0];
    for (let i = 0; i < maxPresses && current.length > 0; i++) {
      const next: number[] = [];
      for (const value of current) {
        for (const button of this.buttons) {
          const result = this.press(button, value);
          if (!seen.has(result)) {
            seen.add(result);
            next.push(result);
          }
        }
      }
      current = next;
    }
    return seen;
  }
}

const sum = (values: Set<number>) => [...values].reduce((a, b) => a + b, 0);

const text = readFileSync(process.argv[2] ?? "input.txt", "utf8");
const buttons = [...text.matchAll(/\[([^\]]+)\]/g)].map(m => Button.parse(m[1]));

console.log(sum(new Microwave(buttons).reachable(3)));

// part 2
console.log(sum(new Microwave(buttons, 9999).reachable()));
