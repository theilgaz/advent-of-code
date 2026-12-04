use std::fs;

// how many steps forward on the wheel, same color is a full turn (6)
fn dist(from: usize, to: usize) -> usize {
    (to + 6 - from - 1) % 6 + 1
}

fn main() {
    let text = fs::read_to_string("input.txt").unwrap();
    let colors = "roygbv";

    // turn every letter into its place on the wheel, like "roygbv".IndexOf(c)
    let mut program: Vec<usize> = Vec::new();
    for c in text.trim().chars() {
        let index = colors.find(c).unwrap();
        program.push(index);
    }

    // part 1: just walk the program in order
    let mut pos: usize = 0;
    let mut part1: usize = 0;
    for &next in &program {
        part1 += dist(pos, next);
        pos = next;
    }

    // part 2: count how many of each color we still have to visit
    let mut left: [usize; 6] = [0; 6];
    for &c in &program {
        left[c] += 1;
    }

    pos = 0;
    let mut part2: usize = 0;
    for _ in 0..program.len() {
        // same color is 6 away, the one behind it 5, and so on
        let mut next = pos;
        while left[next] == 0 {
            next = (next + 5) % 6;
        }
        left[next] -= 1;
        part2 += dist(pos, next);
        pos = next;
    }

    println!("Part 1: {}", part1);
    println!("Part 2: {}", part2);
}
