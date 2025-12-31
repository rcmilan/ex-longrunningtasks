namespace LongRunningTasks.Workers.Pi

open System.Numerics

module Chudnovsky =

    let private C = 426880I * BigInteger.Sqrt(10005I)

    let private factorial n =
        [1I .. n] |> List.fold (*) 1I

    let private term k =
        let numerator =
            factorial (6I * k) * (545140134I * k + 13591409I)

        let denominator =
            factorial (3I * k) *
            (factorial k |> fun x -> x * x * x) *
            (BigInteger.Pow(640320, int (3I * k)))

        let sign = if k % 2I = 0I then 1I else -1I
        sign * numerator / denominator

    let piDigits digits =
        let terms = (digits / 14) + 1
        let sum =
            [0I .. bigint terms]
            |> List.map term
            |> List.fold (+) 0I

        let pi = C / sum
        pi.ToString()
