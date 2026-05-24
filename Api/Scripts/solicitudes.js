alert("VERSION NUEVA");

document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById("formSolicitud");

    const apiUrl = form.getAttribute("data-api-url");

    const mensaje = document.getElementById("mensaje");

    const tablaSolicitudes =
        document.getElementById("tablaSolicitudes");

    const fechaSolicitud =
        document.getElementById("fechaSolicitud");

    fechaSolicitud.value =
        new Date().toISOString().split("T")[0];

    cargarSolicitudes();

    form.addEventListener("submit", async function (event) {

        event.preventDefault();
        const solicitud = {

            NombreCompleto:
                document.getElementById("nombreCompleto").value.trim(),

            Correo:
                document.getElementById("correo").value.trim(),

            AreaSolicitante:
                document.getElementById("areaSolicitante").value,

            TipoProblema:
                document.getElementById("tipoProblema").value,

            Descripcion:
                document.getElementById("descripcion").value.trim(),

            Prioridad:
                document.getElementById("prioridad").value,

            FechaSolicitud:
                document.getElementById("fechaSolicitud").value
        };

        console.log("OBJETO:", solicitud);

        if (solicitud.Descripcion.length < 10) {

            mostrarMensaje(
                "La descripción debe tener al menos 10 caracteres.",
                "error"
            );

            return;
        }

        try {

            const respuesta = await fetch(apiUrl, {

                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify(solicitud)
            });

            if (!respuesta.ok) {

                const errorTexto =
                    await respuesta.text();

                console.error(errorTexto);

                mostrarMensaje(
                    "No se pudo registrar la solicitud.",
                    "error"
                );

                return;
            }

            mostrarMensaje(
                "Solicitud registrada correctamente.",
                "exito"
            );

            form.reset();

            fechaSolicitud.value =
                new Date().toISOString().split("T")[0];

            cargarSolicitudes();

        } catch (error) {

            console.error(error);

            mostrarMensaje(
                "Error de conexión con la API RESTful.",
                "error"
            );
        }
    });

    async function cargarSolicitudes() {

        try {

            const respuesta = await fetch(apiUrl);

            const datos = await respuesta.json();

            tablaSolicitudes.innerHTML = "";

            if (datos.length === 0) {

                tablaSolicitudes.innerHTML = `
                    <tr>
                        <td colspan="7">
                            No hay solicitudes registradas.
                        </td>
                    </tr>
                `;

                return;
            }

            datos.forEach(function (solicitud) {

                const fila =
                    document.createElement("tr");

                fila.innerHTML = `
                    <td>${solicitud.Id}</td>

                    <td>${solicitud.NombreCompleto}</td>

                    <td>${solicitud.AreaSolicitante}</td>

                    <td>${solicitud.TipoProblema}</td>

                    <td>${solicitud.Prioridad}</td>

                    <td>${solicitud.Estado}</td>

                    <td>

                        <button
                            class="btn-tabla btn-resolver"
                            onclick="actualizarEstado(${solicitud.Id})">

                            Resolver

                        </button>

                        <button
                            class="btn-tabla btn-eliminar"
                            onclick="eliminarSolicitud(${solicitud.Id})">

                            Eliminar

                        </button>

                    </td>
                `;

                tablaSolicitudes.appendChild(fila);
            });

        } catch (error) {

            console.error(error);

            mostrarMensaje(
                "No se pudo cargar el historial.",
                "error"
            );
        }
    }

    window.actualizarEstado = async function (id) {

        try {

            const respuesta = await fetch(
                `${apiUrl}/${id}/estado`,
                {
                    method: "PUT",

                    headers: {
                        "Content-Type": "application/json"
                    },

                    body: JSON.stringify({
                        Estado: "Resuelto"
                    })
                }
            );

            if (!respuesta.ok) {

                mostrarMensaje(
                    "No se pudo actualizar el estado.",
                    "error"
                );

                return;
            }

            mostrarMensaje(
                "Estado actualizado correctamente.",
                "exito"
            );

            cargarSolicitudes();

        } catch (error) {

            console.error(error);

            mostrarMensaje(
                "Error al conectar con la API.",
                "error"
            );
        }
    };

    window.eliminarSolicitud = async function (id) {

        const confirmar = confirm(
            "¿Está seguro de eliminar esta solicitud?"
        );

        if (!confirmar) {
            return;
        }

        try {

            const respuesta = await fetch(
                `${apiUrl}/${id}`,
                {
                    method: "DELETE"
                }
            );

            if (!respuesta.ok) {

                mostrarMensaje(
                    "No se pudo eliminar la solicitud.",
                    "error"
                );

                return;
            }

            mostrarMensaje(
                "Solicitud eliminada correctamente.",
                "exito"
            );

            cargarSolicitudes();

        } catch (error) {

            console.error(error);

            mostrarMensaje(
                "Error al conectar con la API.",
                "error"
            );
        }
    };

    function mostrarMensaje(texto, tipo) {

        mensaje.textContent = texto;

        mensaje.className =
            "mensaje " + tipo;
    }
});