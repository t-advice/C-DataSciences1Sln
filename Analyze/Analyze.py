import sys
import json
import numpy as np
import pandas as pd

def main():
    # Read passed JSON file path or raw data
    file_path = sys.argv[1] if len(sys.argv) > 1 else 'data.json'
    
    with open(file_path, 'r') as f:
        draws = json.load(f)

    flat_numbers = [num for sublist in draws for num in sublist]
    row_sums = [sum(row) for row in draws]
    
    # Frequency counts (1-36)
    counts = pd.Series(flat_numbers).value_counts().reindex(range(1, 37), fill_value=0)
    
    # Basic Statistical metrics
    mean_sum = np.mean(row_sums)
    std_sum = np.std(row_sums)

    # Weighted random pick based on historical frequencies
    probabilities = counts / counts.sum()
    
    # Generate balanced picks targeting mean draw statistics
    candidate = []
    while len(candidate) < 5:
        pick = np.random.choice(range(1, 37), p=probabilities)
        if pick not in candidate:
            candidate.append(pick)
            
    candidate.sort()

    output = {
        "most_frequent": counts.head(5).index.tolist(),
        "least_frequent": counts.tail(5).index.tolist(),
        "historical_mean_sum": round(float(mean_sum), 2),
        "historical_std_dev": round(float(std_sum), 2),
        "generated_prediction": candidate,
        "prediction_sum": sum(candidate)
    }

    print(json.dumps(output))

if __name__ == "__main__":
    main()