
using System.Diagnostics;
using ScottPlot;
namespace Opdracht_1
{
    internal class Program
    {
        int[][] population;
        long fitnessEvals;
        double bestAvgGen = 0, bestStdGen = 0;//needs to be tracked and reported for the minimal succesfull pop size
        double bestAvgEval = 0, bestStdEval = 0;//needs to be tracked and reported for the minimal succesfull pop size
        double bestAvgCPUTime = 0, bestStdCPUTime = 0;//needs to be tracked and reported for the minimal succesfull pop size
        List<double> propPercentage = new List<double>();
        List<double> propSelectionError = new List<double>();
        List<double> propCorrectSelection = new List<double>();
        List<List<int[]>> propSchema1 = new List<List<int[]>>();
        List<List<int[]>> propSchema0 = new List<List<int[]>>();
        List<double> propAvg1 = new List<double>();
        List<double> propAvg0 = new List<double>();
        List<double> propSTD1 = new List<double>();
        List<double> propSTD0 = new List<double>();





        Random rnd = new Random();
        static void Main(string[] args)
        {
            //our population consists of binarystrings with length of 40

            Program test = new Program();
            // test.RunExperiments();
            test.SavePropValues();
            test.Plot();
            Console.WriteLine("saved prop(t)");
        }

        /// <summary>
        /// Get our starting population
        /// </summary>
        /// <param name="popsize">The amount of pops you want to start with</param>
        void Init(int popsize)
        {
            population = new int[popsize][];
            for (int i = 0; i < popsize; i++)
            {
                population[i] = GetRandom(40);
            }
        }
        /// <summary>
        /// Get the next population given the current one
        /// </summary>
        /// <param name="population">The current population</param>
        /// <param name="crossoverMethod">The crossover method we use</param>
        /// <param name="fitnessMethod">The scoring method we use</param>
        /// <returns></returns>
        (int[][], bool) Step(int[][] population, Func<int[], int[], int[][]> crossoverMethod, Func<int[], double> fitnessMethod)
        {
            bool improvement = false;
            rnd.Shuffle(population);
            for (int i = 0; i < population.Length; i += 2)
            {
                var (newPopulation, improvementThisSubset) = GetNewPop(population[i], population[i + 1], crossoverMethod, fitnessMethod);
                population[i] = newPopulation[0];
                population[i + 1] = newPopulation[1];
                if (improvementThisSubset)
                {
                    improvement = true;
                }
            }
            return (population, improvement);
        }
        /// <summary>
        /// Given two parents, calculate the children and return the best 2 as well as if there has been an improvement
        /// </summary>
        /// <param name="p1">Parent 1</param>
        /// <param name="p2">Parent 2</param>
        /// <param name="crossoverMethod">The crossover method</param>
        /// <param name="fitnessMethod">The fitness method</param>
        /// <returns></returns>
        (int[][], bool) GetNewPop(int[] p1, int[] p2, Func<int[], int[], int[][]> crossoverMethod, Func<int[], double> fitnessMethod)
        {
            int[][] newPopulation = new int[2][];
            int[][] children = crossoverMethod(p1, p2); //crossover operation
            int[][] family = new int[][] { p1, p2, children[0], children[1] };

            double[] fitnessValues = new double[family.Length];
            for (int i = 0; i < family.Length; i++)
            {
                fitnessValues[i] = fitnessMethod(family[i]);
            }

            double bestParentFitness = Math.Max(fitnessValues[0], fitnessValues[1]);
            double bestChildFitness = Math.Max(fitnessValues[2], fitnessValues[3]);

            bool improvement = bestChildFitness > bestParentFitness; //check if there is an improvement (needed for GA stopping criteria)

            int maxindex = 0;
            double max = 0;
            int secondmaxindex = 0;
            double secondmax = 0;

            for (int i = 0; i < family.Length; i++)
            {
                if (fitnessValues[i] >= max) // since comparison is >= it gives priority to the last ones, i.e. the children
                {
                    secondmax = max;
                    secondmaxindex = maxindex;
                    max = fitnessValues[i];
                    maxindex = i;
                }
                else if (fitnessValues[i] >= secondmax)
                {
                    secondmax = fitnessValues[i];
                    secondmaxindex = i;
                }
            }
            newPopulation[0] = family[maxindex];
            newPopulation[1] = family[secondmaxindex];
            return (newPopulation, improvement);
        }

        /// <summary>
        /// Generate a random list of 0 and 1
        /// </summary>
        /// <param name="numSize">How big the list should be (40)</param>
        /// <returns></returns>
        int[] GetRandom(int numSize)
        {
            int[] pop = new int[numSize];
            for (int i = 0; i < numSize; i++)
            {
                pop[i] = rnd.Next(2);
            }
            return pop;
        }

        /// <summary>
        /// Print function, used for debugging
        /// </summary>
        void PrintPops()
        {
            foreach (int[] i in population)
            {
                foreach (int k in i)
                {
                    Console.Write(k);
                }
                Console.WriteLine($"fitness = {COfunction(i)}");//Fitness after each individual in population
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="individual"></param>
        /// <returns></returns>
        double COfunction(int[] individual)//added Counting Ones
        {
            fitnessEvals++;
            int fitness = 0;
            foreach (int k in individual)
            {
                fitness += k;
            }
            return fitness;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent1"></param>
        /// <param name="parent2"></param>
        /// <returns></returns>
        int[][] UniformCrossover(int[] parent1, int[] parent2)
        {
            int length = parent1.Length;
            int[] child1 = new int[length];
            int[] child2 = new int[length];

            for (int k = 0; k < length; k++)
            {
                if (rnd.NextDouble() < 0.5)
                {
                    child1[k] = parent1[k];
                    child2[k] = parent2[k];
                }
                else
                {
                    child1[k] = parent2[k];
                    child2[k] = parent1[k];
                }
            }
            return new int[][] { child1, child2 };
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent1"></param>
        /// <param name="parent2"></param>
        /// <returns></returns>
        int[][] TwoXCrossover(int[] parent1, int[] parent2)
        {
            int length = parent1.Length;
            int[] child1 = new int[length];
            int[] child2 = new int[length];

            //cuts
            int cut1 = rnd.Next(0, length - 1);
            int cut2 = rnd.Next(cut1 + 1, length);
            for (int k = 0; k < length; k++)
            {
                if (k < cut1 || k >= cut2)
                {
                    child1[k] = parent1[k];
                    child2[k] = parent2[k];
                }
                else
                {
                    child1[k] = parent2[k];
                    child2[k] = parent1[k];
                }

            }
            return new int[][] { child1, child2 };
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="individual"></param>
        /// <returns></returns>
        double TrapDeceptiveTL(int[] individual)
        {
            fitnessEvals++;
            int fitness = 0;
            for (int b = 0; b < 10; b++)
            {
                int ones = 0;
                for (int i = b * 4; i < b * 4 + 4; i++)
                {
                    ones += individual[i];
                }

                if (ones == 4)
                    fitness += 4;
                else
                    fitness += 3 - ones;
            }

            return fitness;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="individual"></param>
        /// <returns></returns>
        double TrapNonDeceptiveTL(int[] individual)
        {
            fitnessEvals++;
            double fitness = 0;
            for (int b = 0; b < 10; b++)
            {
                int ones = 0;
                for (int i = b * 4; i < b * 4 + 4; i++)
                {
                    ones += individual[i];
                }

                if (ones == 4)
                    fitness += 4;
                else
                    fitness += 1.5 - 0.5 * ones;
            }

            return fitness;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="individual"></param>
        /// <returns></returns>
        double TrapDeceptiveNL(int[] individual)
        {
            fitnessEvals++;
            int fitness = 0;
            for (int b = 0; b < 10; b++)
            {
                int ones = 0;
                for (int i = 0; i < 4; i++)
                {
                    int index = b + i * 10;
                    ones += individual[index];
                }

                if (ones == 4)
                    fitness += 4;
                else
                    fitness += 3 - ones;
            }

            return fitness;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="individual"></param>
        /// <returns></returns>
        double TrapNonDeceptiveNL(int[] individual)
        {
            fitnessEvals++;
            double fitness = 0;
            for (int b = 0; b < 10; b++)
            {
                int ones = 0;

                for (int i = 0; i < 4; i++)
                {
                    int index = b + i * 10;
                    ones += individual[index];
                }

                if (ones == 4)
                    fitness += 4;
                else
                    fitness += 1.5 - 0.5 * ones;
            }

            return fitness;
        }
        /// <summary>
        /// Find the minimum population size for a succesful run of up to a maximum of N=1280 using Bisection search
        /// </summary>
        /// <param name="crossoverMethod">The crossover method</param>
        /// <param name="fitnessMethod">The fitness method</param>
        void BisectionSearch(Func<int[], int[], int[][]> crossoverMethod, Func<int[], double> fitnessMethod)
        {
            int low = 10;
            int high = 10;
            bool success = false;

            //Find upper boundary
            while (high <= 1280)
            {
                var result = CheckSuccesOfRun(high, crossoverMethod, fitnessMethod);
                if (result.Item1)
                {
                    success = true;
                    bestAvgGen = result.Item2;
                    bestStdGen = result.Item3;
                    bestAvgEval = result.Item4;
                    bestStdEval = result.Item5;
                    bestAvgCPUTime = result.Item6;
                    bestStdCPUTime = result.Item7;
                    break;
                }
                low = high;
                high *= 2;

            }
            if (!success)
            {
                Console.WriteLine("FAIL, no solution found with population size up to 1280");
                return;
            }

            //Bisection search
            while ((high - low) > 10)
            {
                int middle = (low + high) / 2;
                var result = CheckSuccesOfRun(middle, crossoverMethod, fitnessMethod);
                if (result.Item1)
                {
                    high = middle;
                    bestAvgGen = result.Item2;
                    bestStdGen = result.Item3;
                    bestAvgEval = result.Item4;
                    bestStdEval = result.Item5;
                    bestAvgCPUTime = result.Item6;
                    bestStdCPUTime = result.Item7;
                }
                else
                {
                    low = middle;
                }
            }
            Console.WriteLine($"Optimal population size: {high}");
            Console.WriteLine($"Generations: {bestAvgGen} (std: {bestStdGen})");
            Console.WriteLine($"Fitness evaluations: {bestAvgEval} (std: {bestStdEval})");
            Console.WriteLine($"CPU time: {bestAvgCPUTime} seconds (std: {bestStdCPUTime} seconds)");

        }


        /// <summary>
        /// checks wether a given population size is  succesful in >90% of runs and returns this as a bool and the metrics of these runs
        /// </summary>
        /// <param name="populationSize">Population size</param>
        /// <param name="crossoverMethod">The crossover method</param>
        /// <param name="fitnessMethod">The fitness method</param>
        /// <returns></returns>
        (bool, double, double, double, double, double, double) CheckSuccesOfRun(int populationSize, Func<int[], int[], int[][]> crossoverMethod, Func<int[], double> fitnessMethod)
        {
            int succesCounter = 0;
            double[] numGenerationsArray = new double[10];
            double[] numFitnessEvalsArray = new double[10];
            double[] CPUTime = new double[10];

            for (int i = 0; i < 10; i++)
            {
                Process currentProcess = Process.GetCurrentProcess();
                TimeSpan startCPUTime = currentProcess.TotalProcessorTime;
                double GenerationCounter = 1;
                int noImprovementCounter = 0;
                double popBestFitness;
                Init(populationSize);
                while (noImprovementCounter < 20) //check if optimal solution is found or if average fitness is above a certain threshold
                {
                    popBestFitness = 0;
                    foreach (int[] pop in population)
                    {
                        double currentFitness = fitnessMethod(pop);
                        if (currentFitness > popBestFitness)
                        {
                            popBestFitness = currentFitness;
                        }
                    }

                    if (popBestFitness == 40) //optimal solution is found
                    {
                        succesCounter++;
                        break;
                    }

                    var (newPopulation, improvement) = Step(population, crossoverMethod, fitnessMethod);
                    population = newPopulation;
                    GenerationCounter++;

                    if (improvement)//if there is an improvement, reset the no improvement counter, otherwise increase it
                    {
                        noImprovementCounter = 0;
                    }
                    else
                    {
                        noImprovementCounter++;
                    }
                }

                TimeSpan endCPUTime = currentProcess.TotalProcessorTime;
                numGenerationsArray[i] = GenerationCounter;
                numFitnessEvalsArray[i] = fitnessEvals;
                CPUTime[i] = (endCPUTime - startCPUTime).TotalSeconds;
                fitnessEvals = 0;
            }
            double avgNumGen = numGenerationsArray.Average();
            double stdNumGen = Math.Sqrt(numGenerationsArray.Average(x => Math.Pow(x - avgNumGen, 2)));
            double avgNumEval = numFitnessEvalsArray.Average();
            double stdNumEval = Math.Sqrt(numFitnessEvalsArray.Average(x => Math.Pow(x - avgNumEval, 2)));
            double avgCPUTime = CPUTime.Average();
            double stdCPUTime = Math.Sqrt(CPUTime.Average(x => Math.Pow(x - avgCPUTime, 2)));

            return (succesCounter >= 9, avgNumGen, stdNumGen, avgNumEval, stdNumEval, avgCPUTime, stdCPUTime);
        }

        /// <summary>
        /// runs the 5 experiments 
        /// </summary>
        void RunExperiments()
        {
            Func<int[], double>[] Fitness = new Func<int[], double>[] { COfunction, TrapDeceptiveTL, TrapNonDeceptiveTL, TrapDeceptiveNL, TrapNonDeceptiveNL };
            Func<int[], int[], int[][]>[] Method = new Func<int[], int[], int[][]>[] { UniformCrossover, TwoXCrossover };

            foreach (var fitnessMethod in Fitness)
            {
                foreach (var crossoverMethod in Method)
                {
                    Console.WriteLine($"Experiment: {fitnessMethod.Method.Name} with {crossoverMethod.Method.Name}");
                    BisectionSearch(crossoverMethod, fitnessMethod);
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
        }

        /// <summary>
        /// calculates the proportion of 1 bits in population
        /// </summary>
        /// <param name="population"></param>
        /// <returns></returns>
        double CalculateProportion(int[][] population)
        {
            int TotalOnes = 0;
            int N = population.Length;
            int length = population[0].Length; // 40

            for (int i = 0; i < N; i++)
                for (int j = 0; j < length; j++)
                    TotalOnes += population[i][j];

            return TotalOnes / (double)(N * length);
        }

        /// <summary>
        /// Calculates the selection error and correct selection
        /// </summary>
        /// <param name="pop">pop for checking the errors</param>
        /// <param name="lastpop">pop for checking which need to be checked</param>
        /// <returns></returns>
        (int,int) CalculateSelection(int[][] pop, int[][] lastpop)
        {
            int selErr =0 , corSel =0;
            List<(int, int)> difBit = new List<(int, int)>();
            for (int i = 0; i < lastpop.Length; i += 2)
            {
                for (int j = 0; j < lastpop[i].Length; j++)
                {
                    if (lastpop[i][j] != lastpop[i + 1][j])    
                    {
                        difBit.Add((pop[i][j], pop[i+1][j]));
                    }
                }
                
            }
            foreach ((int i, int j) in difBit)
            {
                if (i==0 && j ==0)
                {
                    selErr++;
                }
                else if (i==1 && j ==1)
                {
                    corSel++;
                }
            }
            return (selErr, corSel);
        }
        (List<int[]>, List<int[]>) CalculateSchem(int[][] pop)
        {
            List<int[]> schem0 = new List<int[]>();
            List<int[]> schem1 = new List<int[]>();
            foreach (int[] i in pop)
            {
                if(i[0] == 0)
                {
                    schem0.Add(i);
                }
                else
                {
                    schem1.Add(i);
                }
            }
            return(schem0, schem1);
        }
        (double,double) CalcAvg(List<int[]>pop)
        {
            if (pop.Count == 0)
            {
                return (0, 0);
            }
            double avg, std;
            List<double> fitness = new List<double>();
            foreach (int[] i in pop)
            {
                fitness.Add(COfunction(i));
            }
            avg = fitness.Average();
            std = Math.Sqrt(fitness.Average(v=>Math.Pow(v-avg,2)));

            return(avg,std);
        }
        /// <summary>
        /// Does one GA run and saves the measured values
        /// </summary>
        void SavePropValues()
        {
            propPercentage.Clear();
            fitnessEvals = 0;
            int N = 200;
            Init(N);
            propPercentage.Add(CalculateProportion(population));
            var (schem0, schem1) = CalculateSchem(population);
            propSchema0.Add(schem0);
            propSchema1.Add(schem1);
            var (avg, std) = CalcAvg(schem0);
            propAvg0.Add(avg);
            propSTD0.Add(std);
            (avg, std) = CalcAvg(schem1);
            propAvg1.Add(std);
            propSTD1.Add(avg);

            int[][] lastPop = copyPop(population);

            //checks if global optimum is found. Counting Ones has no local optima 
            //so we terminate only when the global optimum is reached, beacause it can't get stuck in a local optima
            while (propPercentage[^1] < 1.0)
            {
                var (newPop, improvement) = Step(population, UniformCrossover, COfunction);
                population = newPop;
                propPercentage.Add(CalculateProportion(population));
                var (selErr,corSel) = CalculateSelection(population, lastPop);
                propSelectionError.Add(selErr);
                propCorrectSelection.Add(corSel);
                (schem0, schem1) = CalculateSchem(population);
                propSchema0.Add(schem0);
                propSchema1.Add(schem1);
                (avg, std) = CalcAvg(schem0);
                propAvg0.Add(avg);
                propSTD0.Add(std);
                (avg, std) = CalcAvg(schem1);
                propAvg1.Add(std);
                propSTD1.Add(avg);

                lastPop = copyPop(population);
            }
        }

        /// <summary>
        /// It creates a shallow copy otherwise
        /// </summary>
        /// <param name="pop">list to be copied</param>
        /// <returns></returns>
        int[][] copyPop(int[][] pop) 
        {
            int[][] newl = new int[pop.Length][];
            for (int i = 0; i < pop.Length; i++) 
            {
                newl[i] = pop[i];
            }
            return newl;
        }

        /// <summary>
        /// Makes all the plots and saves them as png files
        /// </summary>
        void Plot()
        {
            //propplot
            var plot = new ScottPlot.Plot();

            int count = propPercentage.Count;
            double[] xs = new double[count];
            double[] ys = new double[count];

            for (int i = 0; i < count; i++)
            {
                xs[i] = i; //generation t
                ys[i] = propPercentage[i]; //prop(t)
            }

            plot.Add.Scatter(xs, ys);

            plot.Title("prop(t) - Counting Ones (N=200, Uniform Crossover)");
            plot.XLabel("Generation t");
            plot.Axes.SetLimitsX(0, count - 1);

            plot.YLabel("Proportion of 1-bits");
            plot.Axes.SetLimitsY(0, 1.1);
            double[] positions = new double[12];
            string[] labels = new string[12];

            for (int i = 0; i < 12; i++)
            {
                double val = i * 0.1;
                positions[i] = val;
                labels[i] = val.ToString("0.0");
            }

            plot.Axes.Left.TickGenerator = new ScottPlot.TickGenerators.NumericManual(positions, labels);
            plot.SavePng("prop_plot.png", 800, 600);
            plot.Clear();

            //selection plot
            count = propSelectionError.Count;
            xs = new double[count];
            ys = new double[count];
            double[] zs = new double[count]; 
            for (int i = 0; i < count; i++)
            {
                xs[i] = i+1; //generation t
                ys[i] = propSelectionError[i];
                zs[i] = propCorrectSelection[i];
            }
            var selErr = plot.Add.Scatter(xs, ys);
            var corSel = plot.Add.Scatter(xs, zs);
            selErr.LegendText = "Selection Error";
            corSel.LegendText = "Correct Selection";
            plot.Legend.Alignment = Alignment.UpperRight;

            plot.Title("Selection errors and correct selections - Counting Ones (N=200, Uniform Crossover)");
            plot.XLabel("Generation t");
            double max = Math.Max(ys.Max(), xs.Max());
            plot.Axes.SetLimitsY(0, 200*5);
            plot.Axes.SetLimitsX(1, count);
            positions = new double[24];
            labels = new string[24];

            for (int i = 0; i < 24; i++)
            {
                double val = i * 50;
                positions[i] = val;
                labels[i] = val.ToString();
            }
            plot.Axes.Left.TickGenerator = new ScottPlot.TickGenerators.NumericManual(positions, labels);
            plot.YLabel("Amount of selection");
            
            plot.SavePng("prop_selection.png", 800, 600);

            plot.Clear();

            //schemata plot
            count = propPercentage.Count;
            xs = new double[count];
            ys = new double[count];
            zs = new double[count];
            for (int i = 0; i < count; i++)
            {
                xs[i] = i + 1; //generation t
                ys[i] = propSchema1[i].Count;
                zs[i] = propSchema0[i].Count;
            }
            var schem1 = plot.Add.Scatter(xs, ys);
            var schem0 = plot.Add.Scatter(xs, zs);
            schem1.LegendText = "Schemata 1";
            schem0.LegendText = "Schemata 0";
            plot.Legend.Alignment = Alignment.UpperLeft;

            plot.Title("Amount of schemata of type 1*** and 0**** - Counting Ones (N=200, Uniform Crossover)");
            plot.XLabel("Generation t");
            plot.Axes.SetLimitsY(0, 220);
            plot.Axes.SetLimitsX(0, count - 1);
            positions = new double[24];
            labels = new string[24];

            for (int i = 0; i < 24; i++)
            {
                double val = i * 20;
                positions[i] = val;
                labels[i] = val.ToString();
            }
            plot.Axes.Left.TickGenerator = new ScottPlot.TickGenerators.NumericManual(positions, labels);
            plot.YLabel("Amount of schemata");

            plot.SavePng("prop_schemata.png", 800, 600);


            plot.Clear();

            //schemata average plot
            count = propPercentage.Count;
            xs = new double[count];
            ys = new double[count];
            zs = new double[count];
            double[] yys = new double[count];
            double[] zzs = new double[count];
            for (int i = 0; i < count; i++)
            {
                xs[i] = i + 1; //generation t
                ys[i] = propAvg1[i];
                zs[i] = propAvg0[i];
                yys[i] = propSTD1[i];
                zzs[i] = propSTD0[i];
            }
            var Avg1 = plot.Add.Scatter(xs, ys);
            var Avg0 = plot.Add.Scatter(xs, zs);
            var Std1 = plot.Add.Scatter(xs, yys);
            var Std0 = plot.Add.Scatter(xs, zzs);
            Avg1.LegendText = "Average fitness of Schemata 1";
            Avg0.LegendText = "Average fitness of Schemata 0";
            Std1.LegendText = "STD of Schemata 1 fitness";
            Std0.LegendText = "STD of Schemata 0 fitness";

            plot.Legend.Alignment = Alignment.UpperLeft;

            plot.Title("Average and standard deviation of the fitness\nfor schemata type 1*** and 0****\nCounting Ones (N=200, Uniform Crossover)");
            plot.XLabel("Generation t");
            plot.Axes.SetLimitsY(0, 42);
            plot.Axes.SetLimitsX(0, count - 1);
            positions = new double[24];
            labels = new string[24];

            for (int i = 0; i < 24; i++)
            {
                double val = i * 4;
                positions[i] = val;
                labels[i] = val.ToString();
            }
            plot.Axes.Left.TickGenerator = new ScottPlot.TickGenerators.NumericManual(positions, labels);
            plot.YLabel("Fitness value");

            plot.SavePng("prop_avg.png", 800, 600);


        }
    }
}
