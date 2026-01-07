import os
import hashlib
import sys
import re

def find_indicators(start_path):
    """
    Scans a directory for known indicators of compromise (IOCs) related to the npm supply chain attack.
    
    Args:
        start_path (str): The root directory to start the scan from.
        
    Returns:
        dict: A dictionary containing the found indicators and the files where they were detected.
    """
    
    # Indicators of Compromise
    MALICIOUS_HASHES = {
        "32d0dbdfef0e5520ba96a2673244267e204b94a49716ea13bf635fa9af6f66bf": "install.js malware",
        "c68e42f416f482d43653f36cd14384270b54b68d6499a6a8e34ce887687de5b441": "first-stage Scavenger loader",
        "5bed39728e404838ecd679df65048abcb443f8c7a9484702a2ded60104b8c4a9": "second-stage Scavenger stealer"
    }
    
    MALICIOUS_DOMAINS = [
        "firebase.su",
        "dieorsuffer.com",
        "smartscreen-api.com",
        "npnjs.com"
    ]
    
    found_indicators = {
        "malicious_hashes": {},
        "malicious_domains": {}
    }
    
    print(f"Starting scan in directory: {start_path}\n")
    
    for dirpath, dirnames, filenames in os.walk(start_path):
        for filename in filenames:
            file_path = os.path.join(dirpath, filename)
            
            # Skip symbolic links to avoid infinite loops and permission issues
            if os.path.islink(file_path):
                continue
            
            try:
                # Calculate file hash
                hasher = hashlib.sha256()
                with open(file_path, 'rb') as afile:
                    buf = afile.read()
                    hasher.update(buf)
                file_hash = hasher.hexdigest()
                
                # Check for malicious hashes
                if file_hash in MALICIOUS_HASHES:
                    indicator_name = MALICIOUS_HASHES[file_hash]
                    if indicator_name not in found_indicators["malicious_hashes"]:
                        found_indicators["malicious_hashes"][indicator_name] = []
                    found_indicators["malicious_hashes"][indicator_name].append(file_path)

                # Check for malicious domains by scanning file content
                with open(file_path, 'r', errors='ignore') as f:
                    content = f.read()
                    for domain in MALICIOUS_DOMAINS:
                        if re.search(r'\b' + re.escape(domain) + r'\b', content):
                            if domain not in found_indicators["malicious_domains"]:
                                found_indicators["malicious_domains"][domain] = []
                            found_indicators["malicious_domains"][domain].append(file_path)
                            
            except Exception as e:
                print(f"Could not scan file {file_path}: {e}")
                
    return found_indicators

if __name__ == "__main__":
    # Get the path of the script itself
    script_dir = os.path.dirname(os.path.abspath(__file__))
    
    # Construct the path to the 'node_modules' folder in the same directory
    npm_packages_path = os.path.join(script_dir, "node_modules")
    
    # Ensure the provided path exists and is a directory
    if not os.path.isdir(npm_packages_path):
        print(f"Error: The 'node_modules' directory was not found at '{npm_packages_path}'.")
        print("Please place this script in the same directory as your 'node_modules' folder.")
        sys.exit(1)

    results = find_indicators(npm_packages_path)
    
    print("\nScan complete. Here are the results:")
    
    if results["malicious_hashes"] or results["malicious_domains"]:
        print("\n--- Found Indicators ---")
        if results["malicious_hashes"]:
            print("\nMalicious Hashes:")
            for indicator, files in results["malicious_hashes"].items():
                print(f"  - {indicator}:")
                for file in files:
                    print(f"    - {file}")
        
        if results["malicious_domains"]:
            print("\nMalicious Domains/URLs:")
            for indicator, files in results["malicious_domains"].items():
                print(f"  - {indicator}:")
                for file in files:
                    print(f"    - {file}")
    else:
        print("\nNo known indicators of compromise found in the specified directory.")