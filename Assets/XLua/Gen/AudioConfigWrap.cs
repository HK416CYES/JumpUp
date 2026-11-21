#if USE_UNI_LUA
using LuaAPI = UniLua.Lua;
using RealStatePtr = UniLua.ILuaState;
using LuaCSFunction = UniLua.CSharpFunctionDelegate;
#else
using LuaAPI = XLua.LuaDLL.Lua;
using RealStatePtr = System.IntPtr;
using LuaCSFunction = XLua.LuaDLL.lua_CSFunction;
#endif

using XLua;
using System.Collections.Generic;


namespace XLua.CSObjectWrap
{
    using Utils = XLua.Utils;
    public class AudioConfigWrap 
    {
        public static void __Register(RealStatePtr L)
        {
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			System.Type type = typeof(AudioConfig);
			Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
			
			
			
			
			
			
			Utils.EndObjectRegister(type, L, translator, null, null,
			    null, null, null);

		    Utils.BeginClassRegister(type, L, __CreateInstance, 11, 0, 0);
			
			
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "GetCoinSound", AudioConfig.GetCoinSound);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "BGM", AudioConfig.BGM);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "OpenShop", AudioConfig.OpenShop);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "CloseShop", AudioConfig.CloseShop);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "PauseGame", AudioConfig.PauseGame);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "UnpauseGame", AudioConfig.UnpauseGame);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "Jump", AudioConfig.Jump);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "Land", AudioConfig.Land);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "StepGrass", AudioConfig.StepGrass);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "BuyOrSell", AudioConfig.BuyOrSell);
            
			
			
			
			Utils.EndClassRegister(type, L, translator);
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CreateInstance(RealStatePtr L)
        {
            
			try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
				if(LuaAPI.lua_gettop(L) == 1)
				{
					
					var gen_ret = new AudioConfig();
					translator.Push(L, gen_ret);
                    
					return 1;
				}
				
			}
			catch(System.Exception gen_e) {
				return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
			}
            return LuaAPI.luaL_error(L, "invalid arguments to AudioConfig constructor!");
            
        }
        
		
        
		
        
        
        
        
        
        
        
        
        
		
		
		
		
    }
}
