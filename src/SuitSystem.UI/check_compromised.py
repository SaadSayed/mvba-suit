import os
import json
import sys
import re

def get_vulnerable_packages():
    """
    Loads a list of vulnerable npm packages from a local JSON file.
    
    Returns:
        dict: A dictionary of {package_name: [list_of_vulnerable_versions]}.
    """
    LOCAL_VULN_FILE = "vulnerabilities.json"
    
    print(f"Loading vulnerability data from local file: {LOCAL_VULN_FILE}...\n")
    
    if not os.path.exists(LOCAL_VULN_FILE):
        print(f"Error: Local file '{LOCAL_VULN_FILE}' not found. Using a hard-coded list as a fallback.")
        return {
            "is-arrayish": ["0.3.3"],
            "error-ex": ["1.3.3"],
            "color-convert": ["3.1.1"],
            "debug": ["4.4.2"]
        }
        
    try:
        with open(LOCAL_VULN_FILE, 'r', encoding='utf-8') as f:
            advisories = json.load(f)

        vulnerable_packages = {}
        if isinstance(advisories, list):
            for advisory in advisories:
                for vulnerability in advisory.get('vulnerabilities', []):
                    package_info = vulnerability.get('package', {})
                    ecosystem = package_info.get('ecosystem')
                    name = package_info.get('name')
                    
                    if ecosystem == 'npm' and name:
                        if name not in vulnerable_packages:
                            vulnerable_packages[name] = []
                            
                        vulnerable_range = vulnerability.get('vulnerable_version_range')
                        if vulnerable_range:
                            vulnerable_packages[name].append(vulnerable_range)
        
        if vulnerable_packages:
            print(f"✅ Found {len(vulnerable_packages)} unique vulnerable packages in the database.")
        else:
            print("⚠️ The vulnerability file contained no packages for the 'npm' ecosystem.")
        
        return vulnerable_packages
        
    except json.JSONDecodeError as e:
        print(f"Error reading {LOCAL_VULN_FILE}: File is corrupted. {e}")
        print("Using a hard-coded list as a fallback.")
        return {
            "is-arrayish": ["0.3.3"],
            "error-ex": ["1.3.3"],
            "color-convert": ["3.1.1"],
            "debug": ["4.4.2"]
        }
    except Exception as e:
        print(f"An unexpected error occurred while processing the file: {e}")
        return {}

def check_npm_versions_dynamic():
    """
    Checks npm packages against a dynamically fetched list of compromised versions.
    """
    
    compromised_list = get_vulnerable_packages()
    
    if not compromised_list:
        print("Failed to get vulnerability data, and the fallback list is empty. Aborting scan.")
        sys.exit(1)

    package_json_path = os.path.join(os.path.dirname(os.path.abspath(__file__)), "package.json")
    
    if not os.path.exists(package_json_path):
        print(f"Error: No package.json found at '{package_json_path}'.")
        print("Please run this script from the root directory of your project.")
        sys.exit(1)
        
    try:
        with open(package_json_path, 'r') as f:
            package_data = json.load(f)

        if 'dependencies' not in package_data and 'devDependencies' not in package_data:
            print("\n✅ No dependencies found in your package.json file. Nothing to scan.")
            sys.exit(0)
            
        dependencies = package_data.get("dependencies", {})
        dev_dependencies = package_data.get("devDependencies", {})
        all_dependencies = {**dependencies, **dev_dependencies}
        
        vulnerable_found = {}
        
        print("Scanning your project dependencies...")
        
        for pkg, version_range in all_dependencies.items():
            if pkg in compromised_list:
                installed_version = version_range.lstrip('^~')
                vulnerable_versions = compromised_list[pkg]
                
                if installed_version in vulnerable_versions:
                    vulnerable_found[pkg] = installed_version
                    
        print("\nScan complete. Here are the results:")
        
        if vulnerable_found:
            print("\n--- ATTENTION: VULNERABLE PACKAGES FOUND ---")
            for pkg, version in vulnerable_found.items():
                print(f"  - Package: {pkg}")
                print(f"    Installed Version: {version}")
                print(f"    Known Vulnerable Versions: {', '.join(compromised_list[pkg])}")
        else:
            print("\n✅ No known vulnerable packages were found in your dependencies.")
            
    except json.JSONDecodeError:
        print(f"Error: The package.json file at '{package_json_path}' is not a valid JSON file.")
    except Exception as e:
        print(f"An unexpected error occurred: {e}")

if __name__ == "__main__":
    check_npm_versions_dynamic()