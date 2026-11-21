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
    public class GameUIServiceWrap 
    {
        public static void __Register(RealStatePtr L)
        {
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			System.Type type = typeof(GameUIService);
			Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
			
			
			
			
			
			
			Utils.EndObjectRegister(type, L, translator, null, null,
			    null, null, null);

		    Utils.BeginClassRegister(type, L, __CreateInstance, 19, 4, 0);
			Utils.RegisterFunc(L, Utils.CLS_IDX, "EnsureInitialized", _m_EnsureInitialized_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "GetScreenState", _m_GetScreenState_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "ShowPanel", _m_ShowPanel_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "HidePanel", _m_HidePanel_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "OpenWindow", _m_OpenWindow_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "CloseWindow", _m_CloseWindow_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "ShowDead", _m_ShowDead_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "CallHud", _m_CallHud_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetFogAlpha", _m_SetFogAlpha_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "HandleHudAction", _m_HandleHudAction_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "RefreshShop", _m_RefreshShop_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "ShowToast", _m_ShowToast_xlua_st_);
            
			
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "Hud", GameUIService.Hud);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "Shop", GameUIService.Shop);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "Pause", GameUIService.Pause);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "Notice", GameUIService.Notice);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "Dead", GameUIService.Dead);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "Toast", GameUIService.Toast);
            
			Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Frame", _g_get_Frame);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Ready", _g_get_Ready);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "CurrentWindowId", _g_get_CurrentWindowId);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "IsTransitioning", _g_get_IsTransitioning);
            
			
			
			Utils.EndClassRegister(type, L, translator);
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CreateInstance(RealStatePtr L)
        {
            return LuaAPI.luaL_error(L, "GameUIService does not have a constructor!");
        }
        
		
        
		
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EnsureInitialized_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
			    int gen_param_count = LuaAPI.lua_gettop(L);
            
                if(gen_param_count == 1&& translator.Assignable<UnityEngine.Events.UnityAction>(L, 1)) 
                {
                    UnityEngine.Events.UnityAction _callback = translator.GetDelegate<UnityEngine.Events.UnityAction>(L, 1);
                    
                    GameUIService.EnsureInitialized( _callback );
                    
                    
                    
                    return 0;
                }
                if(gen_param_count == 0) 
                {
                    
                    GameUIService.EnsureInitialized(  );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
            return LuaAPI.luaL_error(L, "invalid arguments to GameUIService.EnsureInitialized!");
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetScreenState_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    string _id = LuaAPI.lua_tostring(L, 1);
                    
                        var gen_ret = GameUIService.GetScreenState( _id );
                        translator.PushUIFrameworkCoreScreenState(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowPanel_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    string _id = LuaAPI.lua_tostring(L, 1);
                    
                    GameUIService.ShowPanel( _id );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_HidePanel_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    string _id = LuaAPI.lua_tostring(L, 1);
                    
                    GameUIService.HidePanel( _id );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_OpenWindow_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    string _id = LuaAPI.lua_tostring(L, 1);
                    
                    GameUIService.OpenWindow( _id );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CloseWindow_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
			    int gen_param_count = LuaAPI.lua_gettop(L);
            
                if(gen_param_count == 2&& (LuaAPI.lua_isnil(L, 1) || LuaAPI.lua_type(L, 1) == LuaTypes.LUA_TSTRING)&& translator.Assignable<UnityEngine.Events.UnityAction>(L, 2)) 
                {
                    string _id = LuaAPI.lua_tostring(L, 1);
                    UnityEngine.Events.UnityAction _completed = translator.GetDelegate<UnityEngine.Events.UnityAction>(L, 2);
                    
                    GameUIService.CloseWindow( _id, _completed );
                    
                    
                    
                    return 0;
                }
                if(gen_param_count == 1&& (LuaAPI.lua_isnil(L, 1) || LuaAPI.lua_type(L, 1) == LuaTypes.LUA_TSTRING)) 
                {
                    string _id = LuaAPI.lua_tostring(L, 1);
                    
                    GameUIService.CloseWindow( _id );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
            return LuaAPI.luaL_error(L, "invalid arguments to GameUIService.CloseWindow!");
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowDead_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                    GameUIService.ShowDead(  );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CallHud_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    string _method = LuaAPI.lua_tostring(L, 1);
                    
                    GameUIService.CallHud( _method );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetFogAlpha_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    float _alpha = (float)LuaAPI.lua_tonumber(L, 1);
                    
                    GameUIService.SetFogAlpha( _alpha );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_HandleHudAction_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    string _action = LuaAPI.lua_tostring(L, 1);
                    
                    GameUIService.HandleHudAction( _action );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RefreshShop_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                    GameUIService.RefreshShop(  );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowToast_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
			    int gen_param_count = LuaAPI.lua_gettop(L);
            
                if(gen_param_count == 3&& (LuaAPI.lua_isnil(L, 1) || LuaAPI.lua_type(L, 1) == LuaTypes.LUA_TSTRING)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)&& (LuaAPI.lua_isnil(L, 3) || LuaAPI.lua_type(L, 3) == LuaTypes.LUA_TSTRING)) 
                {
                    string _message = LuaAPI.lua_tostring(L, 1);
                    float _seconds = (float)LuaAPI.lua_tonumber(L, 2);
                    string _icon = LuaAPI.lua_tostring(L, 3);
                    
                    GameUIService.ShowToast( _message, _seconds, _icon );
                    
                    
                    
                    return 0;
                }
                if(gen_param_count == 2&& (LuaAPI.lua_isnil(L, 1) || LuaAPI.lua_type(L, 1) == LuaTypes.LUA_TSTRING)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)) 
                {
                    string _message = LuaAPI.lua_tostring(L, 1);
                    float _seconds = (float)LuaAPI.lua_tonumber(L, 2);
                    
                    GameUIService.ShowToast( _message, _seconds );
                    
                    
                    
                    return 0;
                }
                if(gen_param_count == 1&& (LuaAPI.lua_isnil(L, 1) || LuaAPI.lua_type(L, 1) == LuaTypes.LUA_TSTRING)) 
                {
                    string _message = LuaAPI.lua_tostring(L, 1);
                    
                    GameUIService.ShowToast( _message );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
            return LuaAPI.luaL_error(L, "invalid arguments to GameUIService.ShowToast!");
            
        }
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Frame(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, GameUIService.Frame);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Ready(RealStatePtr L)
        {
		    try {
            
			    LuaAPI.lua_pushboolean(L, GameUIService.Ready);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_CurrentWindowId(RealStatePtr L)
        {
		    try {
            
			    LuaAPI.lua_pushstring(L, GameUIService.CurrentWindowId);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsTransitioning(RealStatePtr L)
        {
		    try {
            
			    LuaAPI.lua_pushboolean(L, GameUIService.IsTransitioning);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        
        
		
		
		
		
    }
}
