local AudioManager=Class('AudioManager')
function AudioManager:ctor(cs) self.cs=cs; self.clips={} end
function AudioManager:Start() self:PlayBGM(CS.AudioConfig.BGM) end
function AudioManager:Load(path, callback)
    if self.clips[path] then callback(self.clips[path]); return end
    local clip=GameBridge.LoadAudio(path)
    if clip then self.clips[path]=clip; callback(clip) end
end
function AudioManager:PauseAudioSourceAll() self.cs.soundAudiosource:Pause(); self.cs.BGMAudioSource:Pause() end
function AudioManager:ContinueAudioSourceAll() self.cs.soundAudiosource:UnPause(); self.cs.BGMAudioSource:UnPause() end
function AudioManager:PlayAudioClip(path) self:Load(path,function(c) self.cs.soundAudiosource:PlayOneShot(c) end) end
function AudioManager:PlayAudioClipOn(path,source) self:Load(path,function(c) source:PlayOneShot(c) end) end
function AudioManager:PlayAudioClipAt(path,pos) self:Load(path,function(c) Unity.AudioSource.PlayClipAtPoint(c,pos) end) end
function AudioManager:PlayBGM(path) self:Load(path,function(c) self.cs.BGMAudioSource.clip=c; self.cs.BGMAudioSource:Play() end) end
function AudioManager:ExportState() return { clips=self.clips, bgm=self.cs.BGMAudioSource.time } end
function AudioManager:AfterReload(s) self.clips=s.clips or {}; self.cs.BGMAudioSource.time=s.bgm or 0 end
return AudioManager
