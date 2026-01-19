fetch("https://localhost:7154/api/employees")
    .then(response => response.json())
    .then(data => {

        let table = document.getElementById("employeeTable");
        table.innerHTML = "";

        data.forEach(emp => {
            table.innerHTML += `
                <tr>
                    <td>${emp.id}</td>
                    <td>${emp.name}</td>
                    <td>${emp.age}</td>
                    <td>${emp.department}</td>
                    <td>${emp.salary}</td>
                    <td>${emp.city}</td>
                </tr>
            `;
        });
    })
    .catch(error => {
        console.error("Error loading employees:", error);
    });
