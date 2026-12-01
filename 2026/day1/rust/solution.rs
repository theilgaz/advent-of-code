use std::collections::HashMap;
use std::fs;

fn main() {
    let text = fs::read_to_string("input.txt").unwrap();

    // Dictionary<id, count>
    let mut counts: HashMap<i64, i64> = HashMap::new();
    for line in text.lines() {
        let id: i64 = line.parse().unwrap();
        *counts.entry(id).or_insert(0) += 1;
    }

    // OrderByDescending(count)
    let mut pairs: Vec<(i64, i64)> = counts.into_iter().collect();
    pairs.sort_by(|a, b| b.1.cmp(&a.1));
    let ids: Vec<i64> = pairs.iter().map(|p| p.0).collect();

    let n = ids.len();
    println!("Part 1: {}", ids[0] * ids[1] * ids[2]);
    println!("Part 2: {}", ids[n - 1] * ids[n - 2] * ids[n - 3]);
}
