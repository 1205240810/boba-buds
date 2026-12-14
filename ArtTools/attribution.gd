extends SceneTree

# Query the engine binary used for the export, including its compiled-in module list.
func _initialize():
    var dir=OS.get_cmdline_user_args()[0]
    var output=FileAccess.open(dir.path_join("Godot.txt"),FileAccess.WRITE)
    output.store_string(Engine.get_license_text())
    output.close()
    output=FileAccess.open(dir.path_join("Godot-Components.txt"),FileAccess.WRITE)
    for component in Engine.get_copyright_info():
        output.store_line(component.name)
        for part in component.parts:
            output.store_line("Files: "+", ".join(part.files))
            output.store_line("Copyright: "+", ".join(part.copyright))
            output.store_line("License: "+part.license)
        output.store_line("")
    var terms=Engine.get_license_info()
    for item in terms:
        output.store_line("------------ "+item+" ------------")
        output.store_line(terms[item])
    output.close()
    quit()
