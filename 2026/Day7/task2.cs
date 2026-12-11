#:package Microsoft.Z3@4.12.2
using Microsoft.Z3;

using StreamReader sr = File.OpenText("input.txt");

using Context ctx = new Context();
using Solver solver = ctx.MkSolver();

Dictionary<string, (RealExpr x, RealExpr y)> points = new Dictionary<string, (RealExpr x, RealExpr y)>();

string? line;
while((line = sr.ReadLine()) != null)
{
    // A is at 10606,13707
    // B is +17,-161 from A
    // D is between E and B

    string[] split = line.Split(" ");

    if (split[2] == "at")
    {
        if (!points.ContainsKey(split[0])) {points.Add(split[0], (ctx.MkRealConst(split[0] + "x"), ctx.MkRealConst(split[0] + "y")));}

        int x = int.Parse(split[3].Split(",")[0]);
        int y = int.Parse(split[3].Split(",")[1]);

        solver.Add(ctx.MkEq(points[split[0]].x, ctx.MkReal(x)));
        solver.Add(ctx.MkEq(points[split[0]].y, ctx.MkReal(y)));

        continue;
    }

    if (split[3] == "from")
    {
        if (!points.ContainsKey(split[0])) {points.Add(split[0], (ctx.MkRealConst(split[0] + "x"), ctx.MkRealConst(split[0] + "y")));}
        if (!points.ContainsKey(split[4])) {points.Add(split[4], (ctx.MkRealConst(split[4] + "x"), ctx.MkRealConst(split[4] + "y")));}

        int x = int.Parse(split[2].Split(",")[0]);
        int y = int.Parse(split[2].Split(",")[1]);

        solver.Add(ctx.MkEq(points[split[4]].x + ctx.MkReal(x), points[split[0]].x));
        solver.Add(ctx.MkEq(points[split[4]].y + ctx.MkReal(y), points[split[0]].y));

        continue;
    }

    if (split[2] == "between")
    {
        if (!points.ContainsKey(split[0])) {points.Add(split[0], (ctx.MkRealConst(split[0] + "x"), ctx.MkRealConst(split[0] + "y")));}
        if (!points.ContainsKey(split[3])) {points.Add(split[3], (ctx.MkRealConst(split[3] + "x"), ctx.MkRealConst(split[3] + "y")));}
        if (!points.ContainsKey(split[5])) {points.Add(split[5], (ctx.MkRealConst(split[5] + "x"), ctx.MkRealConst(split[5] + "y")));}

        solver.Add(ctx.MkEq(points[split[3]].x + points[split[5]].x, 2*points[split[0]].x));
        solver.Add(ctx.MkEq(points[split[3]].y + points[split[5]].y, 2*points[split[0]].y));

        continue;
    }
}

if (solver.Check() == Status.SATISFIABLE)
{
    Model m = solver.Model;
    Expr x = m.Evaluate(points["X"].x);
    Expr y = m.Evaluate(points["X"].y);

    Console.WriteLine("{0},{1}", x, y);
}