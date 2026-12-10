using System;
using System.Linq;
using Mono.Cecil;

public static class SwitchMenuButtons
{
    public static void Apply(string input, string output, string dependencies)
    {
        var resolver = new DefaultAssemblyResolver();
        foreach (var directory in dependencies.Split(';')) resolver.AddSearchDirectory(directory);
        using (var module = ModuleDefinition.ReadModule(input, new ReaderParameters { AssemblyResolver = resolver }))
        {
            foreach(var pair in new[]{new[]{"MenuEsc","Update"},new[]{"BasicConfirmationDialog","Update"},new[]{"IntroViolenceScreen","Update"}}){
                var method=module.Types.Single(t=>t.Name==pair[0]).Methods.Single(t=>t.Name==pair[1]);
                foreach(var instruction in method.Body.Instructions){
                    var getter=instruction.Operand as MethodReference;
                    if(getter==null||getter.DeclaringType.FullName!="UnityEngine.InputSystem.Gamepad")continue;
                    if(getter.Name!="get_buttonEast"&&getter.Name!="get_buttonSouth")continue;
                    var swapped=new MethodReference(getter.Name=="get_buttonEast"?"get_buttonSouth":"get_buttonEast",getter.ReturnType,getter.DeclaringType){HasThis=getter.HasThis,ExplicitThis=getter.ExplicitThis,CallingConvention=getter.CallingConvention};
                    instruction.Operand=swapped;
                }
            }
            module.Write(output);
        }
    }
}
